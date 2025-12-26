using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Text;
using UnityEngine.SceneManagement;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance { get; private set; }

    [Header("Settings")]
    public bool showDebugLogs = true;

    [Header("Database")]
    public List<QuestData> questPool;

    [Header("Runtime State")]
    public List<QuestInstance> activeQuests = new List<QuestInstance>();
    public List<string> completedQuestIds = new List<string>();
    public int currentDay = 1;
    public int maxDay = 3;

    [Header("UI References")]
    public GameObject victoryPanel; 

    private bool isDayAdvancing = false;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        GameEvents.OnItemPickedUp += HandleItemPickedUp;
        GameEvents.OnEnemyKilled += HandleEnemyKilled;
        GameEvents.OnAreaEntered += HandleAreaEntered;
    }

    private void OnDisable()
    {
        GameEvents.OnItemPickedUp -= HandleItemPickedUp;
        GameEvents.OnEnemyKilled -= HandleEnemyKilled;
        GameEvents.OnAreaEntered -= HandleAreaEntered;
    }

    private void Start()
    {
        // Auto-start quests for Day 1 if empty
        if (activeQuests.Count == 0)
        {
            AcceptQuestsForDay(currentDay);
        }

        PrintQuestStatus("INITIAL START");
    }

    // --- Quest Logic ---

    public void AcceptQuestsForDay(int day)
    {
        // FIX: Menggunakan field integer, bukan string parsing
        var questsForDay = questPool.Where(q => q.availableDay == day).ToList();

        foreach (var qData in questsForDay)
        {
            // Cek duplikasi: jangan ambil jika sudah ada di activeQuests
            if (activeQuests.Any(q => q.data.questId == qData.questId)) continue;

            QuestInstance newQuest = new QuestInstance(qData);
            newQuest.state = QuestState.Active;
            activeQuests.Add(newQuest);
            
            GameEvents.RaiseQuestAccepted(newQuest);
        }
    }

    private void CheckDayCompletion()
    {
        bool anyActiveLeft = activeQuests.Any(q => q.state == QuestState.Active);

        bool pendingInPool = questPool.Any(q => q.availableDay == currentDay && !activeQuests.Exists(aq => aq.data.questId == q.questId) && !completedQuestIds.Contains(q.questId));

        if (!anyActiveLeft && !pendingInPool)
        {
            if (isDayAdvancing) return;

            Debug.Log($"<color=cyan><b>[DAY CLEARED]</b> Semua quest Day {currentDay} selesai!</color>");

            StartCoroutine(AdvanceDayRoutine());
        }
        else
        {
             // Debugging bantu cek kenapa macet
             Debug.Log($"[CheckDay] Active: {anyActiveLeft}, Pending: {pendingInPool}");
        }
    }

    private System.Collections.IEnumerator AdvanceDayRoutine()
    {
        isDayAdvancing = true;

        yield return new WaitForSeconds(2f);

        activeQuests.Clear();

        AdvanceDay();

        isDayAdvancing = false;
    }

    public void AdvanceDay()
    {
        if (currentDay >= maxDay)
        {
            // Jika ya, jangan tambah hari, tapi tamatkan game
            Debug.Log("GAME FINISHED! Triggering Victory...");
            StartCoroutine(VictoryRoutine());
            return;
        }
        
        currentDay++;
        AcceptQuestsForDay(currentDay);
        GameEvents.RaiseDayAdvanced(currentDay);
    }

    System.Collections.IEnumerator VictoryRoutine()
    {
        if (victoryPanel != null) 
        {
            victoryPanel.SetActive(true);
        }

        yield return new WaitForSeconds(5f);

        SceneManager.LoadScene("UI");
    }

    public void RewardQuest(QuestInstance q)
    {
        if (!activeQuests.Contains(q)) return;

        Debug.Log($"[QuestManager] Menyelesaikan Quest: {q.data.title}");

        foreach (var obj in q.objectives)
        {
            if (obj.template.type == ObjectiveType.Collect)
            {
                InventoryController.Instance?.RemoveItemQuantity(obj.template.targetId, obj.template.requiredAmount);
            }
        }

        if (q.data.rewardItems != null)
        {
            foreach (var item in q.data.rewardItems)
            {
                InventoryController.Instance?.AddItemToUI(item);
                
                Debug.Log($"<color=green>[Reward] Player menerima: {item.itemName}</color>");
            }
        }

        if (!completedQuestIds.Contains(q.data.questId))
        {
            completedQuestIds.Add(q.data.questId);
        }

        q.state = QuestState.Rewarded;

        activeQuests.Remove(q);

        CheckDayCompletion();
    }

    // --- Event Handlers (Refactored) ---

    private void HandleItemPickedUp(string itemId, int amount)
    {
        UpdateObjectiveProgress(ObjectiveType.Collect, itemId, amount);
    }

    private void HandleEnemyKilled(string enemyId)
    {
        UpdateObjectiveProgress(ObjectiveType.Kill, enemyId, 1);
    }

    private void HandleAreaEntered(string areaId)
    {
        // Untuk tipe 'GoTo', kita set amount langsung ke requiredAmount agar langsung selesai
        // Atau kirim 1 jika requiredAmount-nya 1.
        UpdateObjectiveProgress(ObjectiveType.GoTo, areaId, 1); 
    }

    
    private void UpdateObjectiveProgress(ObjectiveType type, string targetId, int amountToAdd)
    {
        bool globalChange = false;
        bool justCompleted = false;

        // Loop mundur agar aman jika kita memodifikasi list (meski di sini kita tidak remove quest langsung)
        for (int i = activeQuests.Count - 1; i >= 0; i--)
        {
            QuestInstance quest = activeQuests[i];
            if (quest.state != QuestState.Active) continue;

            bool questUpdated = false;

            foreach (var obj in quest.objectives)
            {
                // Skip jika tipe beda, target beda, atau sudah selesai
                if (obj.template.type != type || obj.template.targetId != targetId || obj.IsCompleted) 
                    continue;

                // Update amount
                // Jika tipe GoTo, logicnya biasanya boolean, tapi pakai int ok saja
                if (type == ObjectiveType.GoTo) 
                    obj.currentAmount = obj.template.requiredAmount;
                else 
                    obj.currentAmount += amountToAdd;

                questUpdated = true;
            }

            if (questUpdated)
            {
                // 1. Cek Komplesi
                if (quest.IsCompleted())
                {
                    RewardQuest(quest);
                    
                    quest.state = QuestState.Completed;
                    GameEvents.RaiseQuestCompleted(quest);
                    justCompleted = true;

                    // Log khusus one-liner yang mencolok
                    if(showDebugLogs) 
                        Debug.Log($"<color=green><b>★ QUEST COMPLETED: {quest.data.title} ★</b></color>");

                    CheckDayCompletion();
                }
                else
                {
                    // 2. Jika belum selesai tapi ada progress, update UI
                    GameEvents.RaiseQuestProgressChanged(quest);
                }
            }
        }

        if (globalChange && showDebugLogs)
        {
            string title = justCompleted ? "UPDATE: QUEST COMPLETED!" : "UPDATE: PROGRESS";
            PrintQuestStatus(title);
        }
    }

    public List<QuestInstance> GetActiveQuests() => activeQuests;

    //Audit Log
    [ContextMenu("Audit: Print Quest Status")]
    public void PrintQuestStatus(string header = "QUEST SYSTEM AUDIT")
    {
        if (!showDebugLogs) return;

        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"<b>=== {header} (Day {currentDay}) ===</b>");
        sb.AppendLine($"Total Active/Completed: {activeQuests.Count}");
        sb.AppendLine("--------------------------------------------------");

        if (activeQuests.Count == 0)
        {
            sb.AppendLine("No Active Quests.");
        }
        else
        {
            foreach (var q in activeQuests)
            {
                // Logic pewarnaan status
                string color = "white";
                string statusIcon = "[?]";
                
                if (q.state == QuestState.Active) 
                {
                    color = "yellow"; 
                    statusIcon = "[ACTIVE]";
                }
                else if (q.state == QuestState.Completed) 
                {
                    color = "#00FF00"; // Bright Green
                    statusIcon = "[DONE]";
                }

                sb.AppendLine($"<color={color}><b>{statusIcon} {q.data.title}</b></color>");
                
                foreach (var obj in q.objectives)
                {
                    // Cek jika objective spesifik ini sudah selesai
                    string objStatus = obj.IsCompleted ? "<color=green>[OK]</color>" : "[  ]";
                    sb.AppendLine($"   {objStatus} {obj.template.description} : {obj.currentAmount} / {obj.template.requiredAmount}");
                }
                sb.AppendLine(""); // Spasi antar quest
            }
        }
        sb.AppendLine("==================================================");
        
        Debug.Log(sb.ToString());
    }

    
}
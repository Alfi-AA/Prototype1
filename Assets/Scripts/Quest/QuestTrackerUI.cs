using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using System.Text;

public class QuestTrackerUI : MonoBehaviour
{
    [Header("Container")]
    public Transform questContainer;

    [Header("Prefabs")]
    public GameObject questEntryPrefab;

    private void OnEnable()
    {
        // Subscribe ke semua state perubahan
        GameEvents.OnQuestAccepted += RefreshUI;
        GameEvents.OnQuestCompleted += RefreshUI;
        GameEvents.OnQuestProgressChanged += RefreshUI;
    }

    private void OnDisable()
    {
        GameEvents.OnQuestAccepted -= RefreshUI;
        GameEvents.OnQuestCompleted -= RefreshUI;
        GameEvents.OnQuestProgressChanged -= RefreshUI;
    }

    private void Start() => Invoke(nameof(Refresh), 0.1f);
    private void RefreshUI(QuestInstance ignored) => Refresh();

    public void Refresh()
    {
        if (QuestManager.Instance == null) return;
        if (questContainer == null)
        {
            Debug.LogError("[QuestTrackerUI] Quest Container belum di-assign di Inspector!");
            return;
        }
        if (questEntryPrefab == null)
        {
            Debug.LogError("[QuestTrackerUI] Quest Entry Prefab belum di-assign! Pastikan drag dari Project Folder.");
            return;
        }

        // 1. bersihkan semua quest entry lama
        foreach (Transform child in questContainer)
        {
            Destroy(child.gameObject);
        }

        var activeQuests = QuestManager.Instance.GetActiveQuests();
        if (activeQuests == null || activeQuests.Count == 0) return;

        // 2. spawn quest entry baru dengan dibatasi 3
        foreach (var q in activeQuests.Where(x => x.state == QuestState.Active || x.state == QuestState.Completed).Take(3))
        {
           GameObject questGO = Instantiate(questEntryPrefab, questContainer);
           var questUI = questGO.GetComponent<QuestEntryUI>();

           if (questUI != null)
            {
                questUI.Setup(q);
            }
            else
            {
                Debug.LogError($"[QuestTrackerUI] Prefab {questEntryPrefab.name} tidak memiliki script QuestEntryUI!");
            }
        }
    }
}
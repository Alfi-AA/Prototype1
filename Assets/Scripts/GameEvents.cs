using System;
using UnityEngine;

public static class GameEvents
{
    // Item pickup: itemId, amount
    public static event Action<string, int> OnItemPickedUp;
    public static void RaiseItemPickedUp(string itemId, int amount = 1)
    {
        Debug.Log($"[GameEvents] RaiseItemPickedUp: {itemId} x{amount}");
        OnItemPickedUp?.Invoke(itemId, amount);
    }

    // Enemy killed: enemyId
    public static event Action<string> OnEnemyKilled;
    public static void RaiseEnemyKilled(string enemyId)
    {
        Debug.Log($"[GameEvents] RaiseEnemyKilled: {enemyId}");
        OnEnemyKilled?.Invoke(enemyId);
    }

    // Area entered: areaId
    public static event Action<string> OnAreaEntered;
    public static void RaiseAreaEntered(string areaId)
    {
        Debug.Log($"[GameEvents] RaiseAreaEntered: {areaId}");
        OnAreaEntered?.Invoke(areaId);
    }

    // Day advanced: newDayIndex (1..7)
    public static event Action<int> OnDayAdvanced;
    public static void RaiseDayAdvanced(int day)
    {
        Debug.Log($"[GameEvents] RaiseDayAdvanced: day {day}");
        OnDayAdvanced?.Invoke(day);
    }

    // Quest lifecycle
    public static event Action<QuestInstance> OnQuestAccepted;
    public static void RaiseQuestAccepted(QuestInstance q)
    {
        Debug.Log($"[GameEvents] RaiseQuestAccepted: {q?.data?.questId} title='{q?.data?.title}'");
        OnQuestAccepted?.Invoke(q);
    }

    // Agar UI bisa update tanpa menunggu quest selesai.
    public static event Action<QuestInstance> OnQuestProgressChanged;
    public static void RaiseQuestProgressChanged(QuestInstance q)
    {
        OnQuestProgressChanged?.Invoke(q);
    }

    public static event Action<QuestInstance> OnQuestCompleted;
    public static void RaiseQuestCompleted(QuestInstance q)
    {
        Debug.Log($"[GameEvents] RaiseQuestCompleted: {q?.data?.questId} title='{q?.data?.title}'");
        OnQuestCompleted?.Invoke(q);
    }
}
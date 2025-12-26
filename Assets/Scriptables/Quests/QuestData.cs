using System.Collections.Generic;
using UnityEngine;
using System;


[CreateAssetMenu(menuName = "Quest/QuestData")]
public class QuestData : ScriptableObject
{
    [Header("Auto Generated")]
    public string questId;
    public string title;
    [TextArea] public string description;

    [Header("Logic")]
    [Range(1, 7)] public int availableDay = 1;
    public List<ObjectiveData> objectives;

    [Header("Rewards")]
    public int rewardXP;
    public List<ItemData> rewardItems;

    private void OnValidate()
    {
         if (string.IsNullOrEmpty(questId))
        {
            questId = Guid.NewGuid().ToString();
            #if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
            #endif
        }

        if (string.IsNullOrEmpty(title))
        {
            title = name;
        }
    }
}

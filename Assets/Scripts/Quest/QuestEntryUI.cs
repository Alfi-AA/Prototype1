using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class QuestEntryUI : MonoBehaviour
{
    [Header("UI Components")]
    public TextMeshProUGUI titleText;
    public Transform objectiveContainer;

    [Header("Prefabs")]
    public GameObject objectivePrefab;

    public void Setup(QuestInstance quest)
    {
        titleText.text = quest.data.title;

        // 1. hapus objective lama
        foreach (Transform child in objectiveContainer)
        {
            Destroy(child.gameObject);
        }

        // 2. spawn objective baru
        foreach (var obj in quest.objectives)
        {
            var objGO = Instantiate(objectivePrefab, objectiveContainer);

            // ambil script controller
            var objUI = objGO.GetComponent<ObjectiveEntryUI>();
            if (objUI != null)
            {
                objUI.Setup(obj);
            }
            else
            {
                Debug.LogWarning("ObjectiveEntryPrefab tidak punya script ObjectiveEntryUI!");
            }
        }
    }
}

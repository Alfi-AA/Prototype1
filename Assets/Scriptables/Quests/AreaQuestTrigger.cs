using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AreaQuestTrigger : MonoBehaviour
{
    [Header("Identitas Area")]
    public string areaId;

    private bool hasTriggered = false; 

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;

        if (other.CompareTag("Player"))
        {
            GameEvents.RaiseAreaEntered(areaId);
            
            Debug.Log($"[AreaTrigger] Player memasuki area: {areaId}");
            
            hasTriggered = true;
        }
    }
}

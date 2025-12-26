using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    public PlayerInventory playerInventory;
    public Transform slotContainer;
    public GameObject slotPrefab;

    private void Start()
    {
        RefreshUI();
    }

    void RefreshUI()
    {
        foreach (Transform child in slotContainer)
            Destroy(child.gameObject);
        
        foreach (var item in playerInventory.items)
        {
            GameObject slot = Instantiate(slotPrefab, slotContainer);
            slot.transform.GetChild(0).GetComponent<Image>().sprite = item.icon;
        }

    }
}

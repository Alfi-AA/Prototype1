using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HotbarSelector : MonoBehaviour
{
    public PlayerInventory inventory;
    public int hotbarSize = 8;

    // Update is called once per frame
    void Update()
    {
        CheckInputHotbar();
    }

    void CheckInputHotbar()
    {
        for (int i = 0; i < hotbarSize; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                SelectHotbarSlot(i);
            }
        }
    }

    void SelectHotbarSlot(int index)
    {
        if (index >= inventory.items.Count)
        {
            Debug.Log($"Hotbar {index + 1} kosong → Unequip");
            inventory.Unequip();
            return;
        }

        ItemData item = inventory.items[index];

        if (item == null)
        {
           Debug.Log($"Hotbar {index + 1} kosong → Unequip");
            inventory.Unequip();
        }
        else
        {
            Debug.Log($"Hotbar {index + 1} Equip: {item.itemName}");
            inventory.EquipItem(item);
        }
    }
}

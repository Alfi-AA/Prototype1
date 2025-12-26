using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerEquipment : MonoBehaviour
{
    public Transform weaponHoldOffset;
    public InventoryController inventoryController;

    public ItemData CurrentEquippedItem {get; private set;}

    private GameObject equippedInstance;
    private int equippedSlotIndex = -1; // track slot mana yang sedang equipped

    private void Update()
    {
        // check input keyboard 1-8 untuk equip/unequip dari slot
        for (int i = 0; i < 8; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                HandleSlotInput(i);
            }
        }
    }

    private void HandleSlotInput(int slotIndex)
    {
        if (inventoryController == null)
        {
            Debug.LogWarning("[Equipment] InventoryController NULL!");
            return;
        }

        // jika slot yang diklik adalah slot yang sedang equipped, unequip
        if (equippedSlotIndex == slotIndex)
        {
            Unequip();
            return;
        }

        // get item data dari slot tersebut
        ItemData itemAtSlot = inventoryController.GetItemDataAtSlot(slotIndex);
        if (itemAtSlot != null)
        {
            Equip(itemAtSlot);
            equippedSlotIndex = slotIndex;
        }
        else
        {
            // slot kosong, unequip jika ada yang equipped
            Unequip();
        }
    }

    public void Equip(ItemData item)
    {
        Unequip();

        if (item == null || item.worldPrefab == null)
        {
            Debug.LogWarning("[Equipment] Item null atau tidak punya worldPrefab");
            return;
        }

        CurrentEquippedItem = item;

        equippedInstance = Instantiate(item.worldPrefab, weaponHoldOffset);

        equippedInstance.transform.localPosition = Vector3.zero;
        equippedInstance.transform.localRotation = Quaternion.identity;
        equippedInstance.transform.localScale = Vector3.one;

        RemovePhysicsOnEquipped(equippedInstance);

        Weapon weaponScript = equippedInstance.GetComponent<Weapon>();
        if (weaponScript != null)
        {
            weaponScript.Initialize(this.gameObject);
        }

        Debug.Log($"[Equipment] Equip: {item.itemName} (Type: {item.itemType})");
    }

    public void Unequip()
    {
        if (equippedInstance != null)
        {
            Destroy(equippedInstance);
            equippedInstance = null;
        }

        CurrentEquippedItem = null;
        equippedSlotIndex = -1;
        Debug.Log("[Equipment] Unequip");
    }

    private void RemovePhysicsOnEquipped(GameObject obj)
    {
        // Instead of destroying colliders/rigidbodies (which removes MeshCollider used for damage),
        // make rigidbodies kinematic and convert colliders to triggers so weapon can still register hits.
        foreach (var rb in obj.GetComponentsInChildren<Rigidbody>())
        {
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.velocity = Vector3.zero;
        }

        foreach (var col in obj.GetComponentsInChildren<Collider>())
        {
            // Keep collider but set as trigger so OnTriggerEnter/Exit can be used for damage detection
            if (!col.isTrigger)
                col.isTrigger = true;
        }
    }
}

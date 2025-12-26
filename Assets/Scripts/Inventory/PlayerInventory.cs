using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public static PlayerInventory Instance { get; private set; }
    public List<ItemData> items = new List<ItemData>();
    public InventoryController inventoryUI;
    public PlayerEquipment equipment;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        equipment = GetComponent<PlayerEquipment>();
    }

    public void AddItem(ItemData data, int amount = 1)
    {
        // Tambah item ke list
        for (int i = 0; i < amount; i++)
            items.Add(data);

        Debug.Log($"[INVENTORY] Item ditambah: {data.name} x{amount} | Total item: {items.Count}");

        if (inventoryUI != null)
        {
            inventoryUI.AddItemToUI(data);
        }
        else
        {
            Debug.LogWarning("[PlayerInventory] inventoryUI belum diassign!");
        }

        if (items.Count == amount)
        {
            if (equipment != null)
                equipment.Equip(data);
            else
                Debug.LogWarning("[PlayerInventory] PlayerEquipment not found; cannot auto-equip.");
        }

        // Event ke Quest System — gunakan itemId jika ada, jika tidak fallback ke name
        string idOrName = !string.IsNullOrEmpty(data.itemId) ? data.itemId : data.name;
        GameEvents.RaiseItemPickedUp(idOrName, amount);
    }

    public ItemData GetItemAt(int index)
    {
        if (index < 0 || index >= items.Count) return null;
        return items[index];
    }

    public void EquipItem(ItemData data)
    {
        equipment.Equip(data);
        Debug.Log("[INVENTORY] Equip item: " + data.name);
    }

    public void Unequip()
    {
        equipment.Unequip();
        Debug.Log("[INVENTORY] Unequip item.");
    }

    public void RemoveItem(ItemData itemToRemove)
    {
        if (items.Contains(itemToRemove))
        {
            items.Remove(itemToRemove);
            Debug.Log($"[Inventory] Menghapus item: {itemToRemove.itemName}");

            if (inventoryUI != null)
            {
               inventoryUI.RemoveItemFromUI(itemToRemove);
            }
            else
            {
                Debug.LogWarning("[PlayerInventory] inventoryUI null! Tidak bisa update visual.");
            }
        }
        else
        {
            Debug.LogWarning("[Inventory] Item tidak ditemukan di list, gagal hapus.");
        }
    }
}

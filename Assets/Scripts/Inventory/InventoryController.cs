using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryController : MonoBehaviour
{
    public static InventoryController Instance { get; private set; }

    [Header ("UI")]
    public GameObject inventoryPanel;
    public GameObject slotPrefab;
    public int slotCount;

    public GameObject itemIconPrefab;

    public GameObject[] itemPrefabs;

    [HideInInspector]
    public Slot[] slots;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;

        EnsureSlots();
    }

    void EnsureSlots()
    {
        if (inventoryPanel == null)
        {
            Debug.LogError("[InventoryController] inventoryPanel belum diassign!");
            return;
        }

        int existing = inventoryPanel.transform.childCount;
        if (existing > 0)
        {
            slots = new Slot[Mathf.Max(slotCount, existing)];

            for (int i = 0; i < existing; i++)
            {
                Transform child = inventoryPanel.transform.GetChild(i);
                Slot sComp = child.GetComponent<Slot>();
                if (sComp == null)
                {
                Debug.LogWarning("[InventoryController] child tidak punya Slot component: " + child.name);
                // kalau tidak ada, coba add component agar konsisten
                sComp = child.gameObject.AddComponent<Slot>();
                }
                slots[i] = sComp;
            }
        }
        else
        {
            // jika belum ada child sama sekali, siapkan array kosong dulu
            slots = new Slot[slotCount];
        }

        if (existing < slotCount)
        {
            int toCreate = slotCount - existing;
            for (int i = 0; i < toCreate; i++)
            {
                GameObject go = Instantiate(slotPrefab, inventoryPanel.transform);
                go.name = "Slot_" + (existing + i).ToString("00");

                Slot sComp = go.GetComponent<Slot>();
                if (sComp == null)
                    sComp = go.AddComponent<Slot>();

                int idx = existing + i;
                if (idx >= slots.Length)
                {
                    System.Array.Resize(ref slots, idx + 1);
                }
                slots[idx] = sComp;
            }
        }
        Debug.Log("[InventoryController] EnsureSlots created. total slots: " + inventoryPanel.transform.childCount);
    }

    public void AddItemToUI(ItemData data)
    {
        if (inventoryPanel == null)
        {
            Debug.LogError("[InventoryController] inventoryPanel belum diassign!");
            return;
        }

        if (itemIconPrefab == null)
        {
            Debug.LogError("[InventoryController] itemIconPrefab belum diassign! (prefab UI icon)");
            return;
        }

        int slots = inventoryPanel.transform.childCount;
        if (slots == 0)
        {
            Debug.LogError("[InventoryController] Tidak ada slot di inventoryPanel! Pastikan EnsureSlots() sudah jalan.");
            return;
        }

        // cari slot kosong
        for (int i = 0; i < slots; i++)
        {
            Transform slotT = inventoryPanel.transform.GetChild(i);
            Slot slot = slotT.GetComponent<Slot>();
            if (slot == null)
            {
                Debug.LogWarning("[InventoryController] child tidak punya Slot component: " + slotT.name);
                continue;
            }

            if (slot.currentItem == null)
            {
                // instantiate icon UI ke dalam slot
                GameObject newIcon = Instantiate(itemIconPrefab, slotT);
                RectTransform rt = newIcon.GetComponent<RectTransform>();
                if (rt != null)
                {
                    rt.anchoredPosition = Vector2.zero;
                }

                // assign sprite jika ada Image
                Image img = newIcon.GetComponent<Image>();
                if (img != null)
                {
                    img.sprite = data.icon;
                    img.preserveAspect = true;
                }
                else
                {
                    Debug.LogWarning("[InventoryController] itemIconPrefab tidak punya Image component.");
                }

                UIItem uiItem = newIcon.GetComponent<UIItem>();
                if (uiItem == null)
                    uiItem = newIcon.AddComponent<UIItem>();
                
                uiItem.data = data;
                uiItem.currentSlot = slot;
                uiItem.inventoryController = this;
                
                // cari PlayerInventory dari parent atau GetComponent
                PlayerInventory playerInv = GetComponentInParent<PlayerInventory>();
                if (playerInv == null)
                    playerInv = FindObjectOfType<PlayerInventory>();
                uiItem.playerInventory = playerInv;

                slot.currentItem = newIcon;
                newIcon.name = data.itemName + "_icon";

                Debug.Log("[InventoryController] Item icon added to slot " + i + " : " + data.itemName);
                return;
            }
        }

        Debug.LogWarning("[InventoryController] Tidak ada slot kosong untuk item: " + data.itemName);
    
    }

    public Slot GetSlot(int index)
    {
        if (slots == null) return null;
        if (index < 0 || index >= slots.Length) return null;
        return slots[index];
    }

    public int GetSlotIndex(Slot slot)
    {
        for (int i = 0; i < slots.Length; i++)
            if (slots[i] == slot)
                return i;

        return -1;
    }

    // get ItemData dari slot tertentu berdasarkan index
    public ItemData GetItemDataAtSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= slots.Length)
            return null;

        Slot slot = slots[slotIndex];
        if (slot == null || slot.currentItem == null)
            return null;

        UIItem uiItem = slot.currentItem.GetComponent<UIItem>();
        if (uiItem == null)
            return null;

        return uiItem.data;
    }

    public void RemoveItemFromUI(ItemData itemToRemove)
    {
        if (slots == null) return;

        foreach (Slot slot in slots)
        {
            if (slot != null && slot.currentItem != null)
            {
                UIItem uiItem = slot.currentItem.GetComponent<UIItem>();

                if (uiItem != null && uiItem.data == itemToRemove)
                {
                    Destroy(slot.currentItem);
                    slot.currentItem = null;
                    Debug.Log($"[InventoryUI] Icon {itemToRemove.itemName} dihapus dari UI.");
                    return;
                }
            }
        }

        Debug.LogWarning($"[InventoryUI] Gagal menghapus {itemToRemove.itemName}. Icon tidak ditemukan di UI.");
    }

    public void RemoveItemQuantity(string targetId, int amountToRemove)
    {
        int removedCount = 0;

        for (int i = slots.Length - 1; i >= 0; i--)
        {
            if (removedCount >= amountToRemove) break;
            
            Slot slot = slots[i];

            if (slot != null && slot.currentItem != null)
            {
                UIItem uiItem = slot.currentItem.GetComponent<UIItem>();

                if (uiItem != null && uiItem.data.itemId == targetId) 
                {
                    Destroy(slot.currentItem);
                    slot.currentItem = null;

                    removedCount++;
                    Debug.Log($"[Inventory] Menghapus item ID: {targetId} dari slot {i}");
                }
            }
        }
        if (removedCount == amountToRemove)
        {
             Debug.Log($"[Inventory] SUKSES! Berhasil consume {removedCount} {targetId}.");
        }
        else
        {
             Debug.LogWarning($"[Inventory] GAGAL/PARSIAL! Hanya menghapus {removedCount} dari {amountToRemove} item ID: {targetId}.");
        }
    }
}

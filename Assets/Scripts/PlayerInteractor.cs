using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    [Header("Detection Setting")]
    public float interactRange = 2f;
    [Range(0, 1f)] public float heightOffset = 0.5f;
    [Range(0, 2f)] public float forwardOffset = 0.5f;

    public LayerMask interactMask;

    [Header("Dependencies (Assign di Inspector)")]
    public PlayerEquipment playerEquipment;
    public PlayerInventory playerInventory;
    public PlayerStats playerStats;

    [Header("Sockets")]
    public Transform weaponHoldOffset;

    public void OnInteract(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;

        if (TryInteractWorld())
        {
            return;
        }

        TryConsumeHeldItem();
    }

    bool TryInteractWorld()
    {
        Vector3 center = transform.position + (transform.forward * forwardOffset) + (Vector3.up * heightOffset);
        
        Collider[] hits = Physics.OverlapSphere(center, interactRange, interactMask);

        if (hits.Length == 0) return false;

        Interactable nearestInteractable = null;
        float nearestDist = float.MaxValue;

        foreach (Collider c in hits)
        {
            if (c.gameObject == gameObject) continue;

            Interactable interactable = c.GetComponentInParent<Interactable>();

            if (interactable == null) continue;

            float dist = Vector3.Distance(center, c.transform.position);
            if (dist < nearestDist)
            {
                nearestInteractable = interactable;
                nearestDist = dist;
            }
        }

        if (nearestInteractable != null)
        {
            nearestInteractable.Interact(this);
            Debug.Log($"[Interactor] Sukses interact dengan: {nearestInteractable.name}");
            return true;
        }

        return false;
    }

    void TryConsumeHeldItem()
    {
        if (playerEquipment == null || playerStats == null) return;

        ItemData currentItem = playerEquipment.CurrentEquippedItem;

        if (currentItem != null && currentItem.itemType == ItemType.Consumable)
        {
            Debug.Log($"[Interactor] Mencoba memakan {currentItem.itemName}...");

            playerStats.ConsumeItem(currentItem);

            playerInventory.Unequip();

            playerInventory.RemoveItem(currentItem);
        }
        else
        {
            if (currentItem != null)
                Debug.Log($"Item {currentItem.itemName} bukan makanan (Type: {currentItem.itemType})");
            else
                Debug.Log("Tangan kosong, tidak ada yang bisa dimakan/diinteraksikan.");
        }
    }

    // dipanggil oleh Interactable
    public void PickupItem(Interactable item)
    {
        Debug.Log("Picked up: " + item.itemName);

        // 1. Disable physics dulu
        item.OnPickedUp();

        // 2. Pasang ke socket
        Transform t = item.transform;
        t.SetParent(weaponHoldOffset, false);

        // 3. Reset posisi & rotasi & scale
        t.localPosition = Vector3.zero;
        t.localRotation = Quaternion.identity;
        t.localScale = Vector3.one;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 center = transform.position + (transform.forward * forwardOffset) + (Vector3.up * heightOffset);
        Gizmos.DrawWireSphere(center, interactRange);
    }
}

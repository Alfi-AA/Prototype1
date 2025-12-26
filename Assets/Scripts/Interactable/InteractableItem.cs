using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractableItem : Interactable
{
    public ItemData itemData;

    public override void Interact(PlayerInteractor player)
    {
        // Tambah ke inventory
        PlayerInventory inv = player.GetComponent<PlayerInventory>();
        if (inv != null)
        {
            inv.AddItem(itemData);
        }

        player.PickupItem(this);
        Destroy(gameObject);
    }
}

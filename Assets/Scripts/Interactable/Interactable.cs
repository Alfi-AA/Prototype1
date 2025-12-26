using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Interactable : MonoBehaviour
{
    public enum InteractType {Pickup, None}
    public InteractType type = InteractType.None;

    public string itemName = "Item";

    public virtual void Interact(PlayerInteractor player)
    {
        if (type == InteractType.Pickup)
        {
            player.PickupItem(this);
        }
    }

    public virtual void OnPickedUp() {}
}

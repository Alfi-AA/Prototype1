using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Dependencies")]
    public Health health;
    public Thirst thirst;
    public Hunger hunger;

    private void Awake()
    {
        if (health == null) health = GetComponent<Health>();
        if (hunger == null) hunger = GetComponent<Hunger>();
        if (thirst == null) thirst = GetComponent<Thirst>();
    }

    public void ConsumeItem(ItemData item)
    {
        if (item.itemType != ItemType.Consumable) return;

        Debug.Log($"[PlayerStats] Mengonsumsi {item.itemName}");

        if (item.healthRestoreAmount > 0 && health != null)
        {
            health.Heal(item.healthRestoreAmount);
        }

        if (item.hungerRestoreAmount > 0 && hunger != null)
        {
            hunger.AddHunger(item.hungerRestoreAmount);
        }

        if (item.thirstRestoreAmount > 0 && thirst != null)
        {
            thirst.AddThirst(item.thirstRestoreAmount);
        }
    }
}

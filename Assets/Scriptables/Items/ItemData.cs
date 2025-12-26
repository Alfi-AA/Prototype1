using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Unity.VisualScripting;

public enum ItemType
{
    Resource,       // Kayu, Batu, Buah (Tidak bisa nyerang)
    Consumable,     // Potion, Makanan
    WeaponSlash,    // Kapak, Pedang (Animasi Slash)
    WeaponThrust,   // Tombak (Animasi Tusuk)
    WeaponBow,      // Busur Panah (Animasi Nembak)
}

[CreateAssetMenu(fileName = "NewItemData", menuName = "Inventory/ItemData")]
public class ItemData : ScriptableObject
{
    [Header("Auto Generated (Jangan ubah manual)")]
    public string itemId;

    [Header("Item Info")]
    public string itemName;
    public Sprite icon;
    public GameObject worldPrefab;

    [TextArea]
    public string description;

    [Header("Behaviour")]
    public bool isEquipable;
    public ItemType itemType;

    [Header("Consumable Stats")]
    // Data ini hanya relevan jika ItemType == Consumable
    public int healthRestoreAmount;
    public float hungerRestoreAmount;
    public float thirstRestoreAmount;

    private void OnValidate()
    {
        // Generate unique ID ONLY when empty
        if (string.IsNullOrEmpty(itemId))
        {
            itemId = Guid.NewGuid().ToString(); 
            #if UNITY_EDITOR
            Debug.Log($"[ItemData] Auto-generated ID: {itemId} for asset {name}");
            #endif
        }
    }
}

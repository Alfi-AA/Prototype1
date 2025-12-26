using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttackHandler : MonoBehaviour
{
    public PlayerEquipment playerEquipment;
    public Animator playerAnimator;

    [Header("Input Settings")]
    public float attackCooldown = 0.5f;
    private float lastAttackTime;

    public void OnAttackInput(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;

        if (Time.time < lastAttackTime + attackCooldown) return;

        ItemData currentItem = playerEquipment.CurrentEquippedItem;
        if (currentItem == null)
        {
            Debug.Log("Tangan kosong, tidak bisa nyerang.");
            return;
        }

        if (currentItem.itemType == ItemType.Resource || currentItem.itemType == ItemType.Consumable)
        {
            Debug.Log($"Sedang memegang {currentItem.itemName}, tidak bisa dipakai nyerang.");
            // Opsional: Logic makan buah bisa ditaruh di sini
            return;
        }

        PerformAttack(currentItem.itemType);
    }

    private void PerformAttack(ItemType type)
    {
        lastAttackTime = Time.time;

        switch (type)
        {
            case ItemType.WeaponSlash:
                playerAnimator.SetTrigger("AttackSlash"); // Ubah nama trigger di Animator kamu jadi "AttackSlash" biar spesifik
                break;
            
            case ItemType.WeaponThrust:
                playerAnimator.SetTrigger("AttackStab"); // Untuk Tombak nanti
                break;
            
            case ItemType.WeaponBow:
                playerAnimator.SetTrigger("AttackShoot"); // Untuk Panah nanti
                break;
        }
    }

    public void OnWeaponEnableHitbox()
    {
        Weapon currentWeapon = playerEquipment.weaponHoldOffset.GetComponentInChildren<Weapon>();
        if (currentWeapon != null)
        {
            currentWeapon.EnableHitbox();
        }
    }

    public void OnWeaponDisableHitbox()
    {
        Weapon currentWeapon = playerEquipment.weaponHoldOffset.GetComponentInChildren<Weapon>();
        if (currentWeapon != null)
        {
            currentWeapon.DisableHitbox();
        }
    }
}

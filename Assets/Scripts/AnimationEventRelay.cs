using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationEventRelay : MonoBehaviour
{
    private PlayerAttackHandler attackHandler;

    private void Awake()
    {
        attackHandler = GetComponentInParent<PlayerAttackHandler>();
    }
    public void OnWeaponEnableHitbox()
    {
        if (attackHandler != null) attackHandler.OnWeaponEnableHitbox();
    }

    public void OnWeaponDisableHitbox()
    {
        if (attackHandler != null) attackHandler.OnWeaponDisableHitbox();
    }
   
}

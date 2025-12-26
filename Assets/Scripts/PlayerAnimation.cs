using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator anim;
    private PlayerMovement move;

    private void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        move = GetComponent<PlayerMovement>();
    }   

    // Update is called once per frame
    void Update()
    {
        // kirim data grounded 
        anim.SetBool("isGrounded", move.IsGrounded);

        // kirim vertical velocity
        anim.SetFloat("verticalVelocity", move.VerticalVelocity);

        // Falling logic (untuk FallingLoop)
        anim.SetBool("isFalling", move.IsFalling);

        // Move speed
        anim.SetFloat("moveSpeed", move.CurrentSpeed);

        // sprint 
        anim.SetBool("isSprinting", move.IsSprinting);
    }

    public void JumpStart()
    {
        anim.SetTrigger("jumpTrigger");
    }

    public void PlayAttack()
    {
        anim.SetTrigger("Attack");
    }

    public bool IsPlayingAttack()
    {
        return anim.GetCurrentAnimatorStateInfo(0).IsName("MeleeAttack_TwoHanded");
    }
}

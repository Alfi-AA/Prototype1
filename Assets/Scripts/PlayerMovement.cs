using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 10f;

    private bool isSprinting;
    public bool IsSprinting  => isSprinting;

    [Header("Jump Settings")]
    public float jumpForce = 8f;

    public float CurrentSpeed => rb.velocity.magnitude;

    public float VerticalVelocity => rb.velocity.y;


    private Rigidbody rb;
    private Vector2 inputMove;

    private bool wasGrounded;
    private bool landingLock;

    private PlayerAnimation animCtrl;
 


    public bool IsGrounded
    {
        get
        {
            return Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, 0.3f);
        }
    }

    public bool IsFalling => !IsGrounded && rb.velocity.y < -0.1f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        animCtrl = GetComponent<PlayerAnimation>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        inputMove = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            Jump();
        }
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            isSprinting = true;
        }
        else if (context.canceled)
        {
            isSprinting = false;
        }
    }

    public void OnAttack(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
            animCtrl.PlayAttack();
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void Update()
    {
        RotateTowardMouse();

        // deteksi landing
        if (!wasGrounded && IsGrounded)
        {
            StartCoroutine(LandingDelayRoutine());
        }

        wasGrounded = IsGrounded;
    }

    private void Move()
    {
        Vector3 inputDir = new Vector3(inputMove.x, 0f, inputMove.y);


        // Ambil rotasi Y kamera
        Vector3 camForward = Camera.main.transform.forward;
        Vector3 camRight = Camera.main.transform.right;

        // Buat Plane movement
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        // Rotasi input sesuai kamera
        Vector3 moveDir = camForward * inputMove.y + camRight * inputMove.x;

        // Tentukan speed aktual (run atau sprint)
        float currentSpeed = isSprinting ? moveSpeed * 1.7f : moveSpeed;

        if (landingLock)
        {
            rb.velocity = new Vector3(0, rb.velocity.y, 0); // Reset velocity sebelum apply movement
            return;
        }

        // Lock movement saat attack
        if (animCtrl.IsPlayingAttack())
        {
            rb.velocity = new Vector3(0, rb.velocity.y, 0); // Reset velocity sebelum apply movement
            return;
        }

        // Terapkan dalam velocity
        rb.velocity = new Vector3(moveDir.x * currentSpeed, rb.velocity.y, moveDir.z * currentSpeed);

    }

    private void RotateTowardMouse()
    {
        if (animCtrl.IsPlayingAttack())
            return;

        var cam = Camera.main;
        if (cam == null) return;

        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
        Plane ground = new Plane(Vector3.up, transform.position);

        if (ground.Raycast(ray, out float dist))
        {
            Vector3 point = ray.GetPoint(dist);
            Vector3 dir = point - transform.position;

            dir.y = 0f;

            if (dir.sqrMagnitude > 0.01f)
            {
                Quaternion target = Quaternion.LookRotation(dir);
                transform.rotation = Quaternion.Slerp(transform.rotation, target, rotationSpeed * Time.deltaTime);
            }
        }
    } 

    private void Jump()
    {
        if (IsGrounded)
        {
            // reset Y velocity
            rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);

            // lompat
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

            // Trigger animasi lompat
            GetComponent<PlayerAnimation>().JumpStart();
        }
    }

    private IEnumerator LandingDelayRoutine()
    {
        landingLock = true;

        //waktu delay setelah mendarat
        yield return new WaitForSeconds(0.4f);

        landingLock = false;
    }
    
}

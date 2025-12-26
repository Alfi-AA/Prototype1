using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControllerIso : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 25.0f;
    public float rotationSpeed = 10.0f;

    private Camera cam;

    void Start()
    {
        // Cache camera agar tidak dipanggil setiap frame
        cam = Camera.main;
    }

    void Update()
    {
        Vector3 inputDir = GetInputDirection();
        MovePlayer(inputDir);
        RotateTowardMouse();
    }

    // --- INPUT HANDLING ---
    Vector3 GetInputDirection()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        if (cam == null)
            return new Vector3(h, 0f, v);

        Vector3 camForward = cam.transform.forward;
        Vector3 camRight = cam.transform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 movement = camForward * v + camRight * h;

        // Normalisasi agar diagonal tidak lebih cepat
        if (movement.sqrMagnitude > 1f)
            movement.Normalize();

        return movement;
    }

    // --- MOVEMENT ---
    void MovePlayer(Vector3 direction)
    {
        if (direction.sqrMagnitude > 0.0001f)
        {
            transform.Translate(direction * speed * Time.deltaTime, Space.World);
        }
    }

    // --- ROTATION ---
    void RotateTowardMouse()
    {
        if (cam == null) return;

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        Plane groundPlane = new Plane(Vector3.up, new Vector3(0f, transform.position.y, 0f));

        if (groundPlane.Raycast(ray, out float enter))
        {
            Vector3 hitPoint = ray.GetPoint(enter);
            Vector3 lookDir = hitPoint - transform.position;
            lookDir.y = 0f;

            if (lookDir.sqrMagnitude > 0.0001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(lookDir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
            }
        }
    }
}

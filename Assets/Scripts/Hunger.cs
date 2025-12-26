using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Hunger : MonoBehaviour
{
    public float maxHunger = 100f;
    public float currentHunger;

    public float hungerDecreaseRate = 1f; // Hunger berkurang tiap detik
    public float damageInterval = 1f; // damage ke player tiap 1 detik
    public int damageAmount = 1;

    private float damageTimer;
    private float debugTimer;

    public event Action<float, float> OnHungerChanged;

    private Health health;

    // Start is called before the first frame update
    void Start()
    {
        currentHunger = maxHunger;
        health = GetComponent<Health>();
        OnHungerChanged?.Invoke(currentHunger, maxHunger);
        
    }

    // Update is called once per frame
    void Update()
    {
         // Kurangi hunger
        currentHunger -= hungerDecreaseRate * Time.deltaTime;
        currentHunger = Mathf.Clamp(currentHunger, 0, maxHunger);

        OnHungerChanged?.Invoke(currentHunger, maxHunger);

        debugTimer += Time.deltaTime;
        if (debugTimer >= 1f)
        {
            Debug.Log($"[Hunger] {gameObject.name} : {currentHunger}/{maxHunger}");
            debugTimer = 0f;
        }

        // jika sampai nol mulai terkena damage
        if (currentHunger <= 0)
        {
            damageTimer += Time.deltaTime;
            if(damageTimer >= damageInterval)
            {
                health?.TakeDamage(damageAmount);
                damageTimer = 0f;
            }
        } else
        {
            damageTimer = 0f;
        }
    }

    public void AddHunger(float amount)
    {
        currentHunger += amount;
        currentHunger = Mathf.Clamp(currentHunger, 0, maxHunger);

        OnHungerChanged?.Invoke(currentHunger, maxHunger);
        Debug.Log($"<color=yellow><b>[HUNGER]</b> Makan +{amount} | Kenyang: {currentHunger}/{maxHunger}</color>");
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Thirst : MonoBehaviour
{
    public float maxThirst = 100f;
    public float currentThirst;

    public float thirstDecreaseRate = 2f; // Thirst berkurang tiap detik
    public float damageInterval = 1f; // damage ke player tiap 1 detik
    public int damageAmount = 2;

    private float damageTimer;
    private float debugTimer = 0f;

    public event Action<float, float> OnThirstChanged;

    private Health health;

    // Start is called before the first frame update
    void Start()
    {
        currentThirst = maxThirst;
        health = GetComponent<Health>();
        OnThirstChanged?.Invoke(currentThirst, maxThirst);
        
    }

    // Update is called once per frame
    void Update()
    {
        currentThirst -= thirstDecreaseRate * Time.deltaTime;
        currentThirst = Mathf.Clamp(currentThirst, 0f, maxThirst);

        OnThirstChanged?.Invoke(currentThirst, maxThirst);

        debugTimer += Time.deltaTime;
        if (debugTimer >= 1f)
        {
            Debug.Log($"[Thirst] {gameObject.name} : {currentThirst}/{maxThirst}");
            debugTimer = 0f;
        }


        if (currentThirst <= 0)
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

    public void AddThirst(float amount)
    {
        currentThirst += amount;
        currentThirst = Mathf.Clamp(currentThirst, 0, maxThirst);

        OnThirstChanged?.Invoke(currentThirst, maxThirst);
        Debug.Log($"<color=cyan><b>[THIRST]</b> Minum +{amount} | Haus: {currentThirst}/{maxThirst}</color>");
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PassiveAnimal : AnimalAI
{
    private void OnEnable()
    {
        if (healthScript) healthScript.OnHealthChanged += HandleDamage;
    }

    private void OnDisable()
    {
        if (healthScript) healthScript.OnHealthChanged -= HandleDamage;
    }

    void HandleDamage(int current, int max)
    {
        if (current < max)
        {
            currentState = AnimalState.Flee;
            Debug.Log($"{gameObject.name} Panik dan Kabur!");
        }
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        switch (currentState)
        {
            case AnimalState.Idle:
            case AnimalState.Wander:
                WanderBehavior();
                break;

            case AnimalState.Flee:
                FleeBehavior(); // Pakai logika bapaknya
                break;
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Health))]
public class EnemyQuestTracker : MonoBehaviour
{
    [Header("Identitas Musuh")]
    public string enemyId;

    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        health.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        health.OnDeath -= HandleDeath;
    }

    void HandleDeath()
    {
        GameEvents.RaiseEnemyKilled(enemyId);
        
        Debug.Log($"[EnemyTracker] Terbunuh: {enemyId}");
    }
}

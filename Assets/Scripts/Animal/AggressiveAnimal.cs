using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AggressiveAnimal : AnimalAI
{
    [Header("Aggressive Settings")]
    public float detectRange = 12f; // Jarak penglihatan
    public float attackRange = 2.5f; // Jarak gigit
    public float attackCooldown = 2f;
    private float attackTimer;

    [Header("Survival")]
    [Range(0, 100)] public int fleeHealthPercent = 30; // Kabur kalau HP < 30%

    // Simpan HP lokal untuk cek persentase
    private int currentHP;

    private void OnEnable()
    {
        if (healthScript) healthScript.OnHealthChanged += UpdateHealth;
    }

    private void OnDisable()
    {
        if (healthScript) healthScript.OnHealthChanged -= UpdateHealth;
    }

    void UpdateHealth(int cur, int max)
    {
        currentHP = cur;
    }

    protected override void Start()
    {
        base.Start();
        if (healthScript) currentHP = healthScript.maxHealth;

        agent.stoppingDistance = attackRange - 0f;
    }

    protected virtual void Update()
    {
        if (IsLowHealth())
        {
            currentState = AnimalState.Flee;
        }
        else if (currentState != AnimalState.Flee)
        {
            CheckSurroundings();
        }

        switch (currentState)
        {
            case AnimalState.Idle:
            case AnimalState.Wander:
                if(agent.stoppingDistance > 0.1f) agent.stoppingDistance = 0f;
                WanderBehavior();
                break;
            case AnimalState.Chase:
                ChaseBehavior();
                break;
            case AnimalState.Attack:
                AttackBehavior();
                break;
            case AnimalState.Flee:
                if (agent.stoppingDistance > 0.1f) agent.stoppingDistance = 0f;
                FleeBehavior();
                break;
        }
    }

    bool IsLowHealth()
    {
        if (healthScript == null) return false;
        float percent = (float)currentHP / healthScript.maxHealth * 100f;
        return percent <= fleeHealthPercent;
    }

    void CheckSurroundings()
    {
        if (playerTarget == null) return;

        float dist = Vector3.Distance(transform.position, playerTarget.position);

        if (dist <= detectRange)
        {
            if (dist <= attackRange)
                currentState = AnimalState.Attack;
            else
                currentState = AnimalState.Chase;
        }
        else
        {
            currentState = AnimalState.Wander;
        }
    }

    void ChaseBehavior()
    {
        agent.isStopped = false; 

        agent.speed = runSpeed;
        agent.stoppingDistance = attackRange - 0.5f; 
        if (agent.stoppingDistance < 0.5f) agent.stoppingDistance = 0.5f;

        agent.SetDestination(playerTarget.position);
    }

    void AttackBehavior()
    {
        agent.isStopped = true;

        Vector3 direction = (playerTarget.position - transform.position).normalized;
        direction.y = 0;
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
        }

        attackTimer += Time.deltaTime;
        if (attackTimer >= attackCooldown)
        {
            Debug.Log($"<color=red>{gameObject.name} MENGGIGIT PLAYER!</color>");

            Health playerHealth = playerTarget.GetComponent<Health>();
            if (playerHealth) playerHealth.TakeDamage(10);

            attackTimer = 0;
        }

        float dist = Vector3.Distance(transform.position, playerTarget.position);

        if (dist > attackRange + 0.5f)
        {
            agent.isStopped = false; // Izinkan jalan lagi
            currentState = AnimalState.Chase;
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public enum AnimalState { Idle, Wander, Chase, Attack, Flee }

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Health))]
public class AnimalAI : MonoBehaviour
{
    [Header("Base Settings")]
    public float walkSpeed = 3.5f;
    public float runSpeed = 6f;
    public float wanderRadius = 10f;
    public float fleeDistance = 15f;

    [Header("Debug State")]
    public AnimalState currentState;

    protected NavMeshAgent agent;
    protected Transform playerTarget;
    protected Health healthScript;
    protected float stateTimer; 

    protected virtual void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        healthScript = GetComponent<Health>();

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) playerTarget = p.transform;
        else Debug.LogWarning("Player tidak ditemukan! Pastikan Player punya Tag 'Player'.");
    }

    // Start is called before the first frame update
    protected virtual void Start()
    {
        currentState = AnimalState.Wander;
        agent.speed = walkSpeed;
    }

    protected void WanderBehavior()
    {
        agent.speed = walkSpeed;

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            stateTimer -= Time.deltaTime;
            if (stateTimer <= 0)
            {
                Vector3 newPos = RandomNavSphere(transform.position, wanderRadius, -1);
                agent.SetDestination(newPos);
                stateTimer = Random.Range(3f, 6f); // Diam 3-6 detik sebelum jalan lagi
            }
        }
    }

    protected void FleeBehavior()
    {
        agent.speed = runSpeed;

        if (playerTarget == null) return;

        float dist = Vector3.Distance(transform.position, playerTarget.position);

        if (dist < fleeDistance)
        {
            Vector3 dirToPlayer = transform.position - playerTarget.position;
            Vector3 newPos = transform.position + dirToPlayer.normalized * 5f;

            NavMeshHit hit;
            NavMesh.SamplePosition(newPos, out hit, 5, 1); // Pastikan titik lari valid di NavMesh
            agent.SetDestination(hit.position);
        }
        else
        {
            currentState = AnimalState.Wander;
        }
    }

    public static Vector3 RandomNavSphere(Vector3 origin, float dist, int layermask)
    {
        Vector3 randomDir = Random.insideUnitSphere * dist;
        randomDir += origin;
        NavMeshHit navHit;
        NavMesh.SamplePosition(randomDir, out navHit, dist, layermask);
        return navHit.position;
    }
}

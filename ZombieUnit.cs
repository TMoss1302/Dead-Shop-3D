using UnityEngine;
using UnityEngine.AI;

public class ZombieUnit : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 2.2f;

    [Header("Attack Settings")]
    public float attackRange = 1.5f;
    public float attackDamage = 20f;
    public float attackCooldown = 1.2f; // Seconds between hits

    private NavMeshAgent agent;
    private Vector3? commandedTarget = null;
    private float nextAttackTime = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (agent != null)
        {
            agent.speed = moveSpeed;
        }
    }

    void Update()
    {
        if (agent == null || !agent.isOnNavMesh) return;

        // Priority 1: Follow player's horde attack command (e.g., a store door/window)
        if (commandedTarget.HasValue)
        {
            agent.isStopped = false;
            agent.SetDestination(commandedTarget.Value);

            if (!agent.pathPending && agent.remainingDistance <= 1.2f)
            {
                commandedTarget = null;
            }
            return;
        }

        // Priority 2: Automatically chase and attack the nearest civilian
        GameObject targetCivilian = FindClosestCivilian();
        if (targetCivilian != null)
        {
            float distanceToTarget = Vector3.Distance(transform.position, targetCivilian.transform.position);

            if (distanceToTarget <= attackRange)
            {
                // Stop moving and attack
                agent.isStopped = true;
                FaceTarget(targetCivilian.transform.position);

                if (Time.time >= nextAttackTime)
                {
                    AttackTarget(targetCivilian);
                    nextAttackTime = Time.time + attackCooldown;
                }
            }
            else
            {
                // Keep chasing
                agent.isStopped = false;
                agent.SetDestination(targetCivilian.transform.position);
            }
        }
    }

    void AttackTarget(GameObject target)
    {
        Health targetHealth = target.GetComponent<Health>();
        if (targetHealth != null)
        {
            targetHealth.TakeDamage(attackDamage);
        }
    }

    void FaceTarget(Vector3 targetPosition)
    {
        Vector3 direction = (targetPosition - transform.position).normalized;
        direction.y = 0; // Keep zombie upright
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    // Called by your player controller when you tell the horde where to attack
    public void CommandMoveTo(Vector3 targetPosition)
    {
        commandedTarget = targetPosition;
    }

    GameObject FindClosestCivilian()
    {
        GameObject[] civilians = GameObject.FindGameObjectsWithTag("Civilian");
        GameObject closest = null;
        float minDist = Mathf.Infinity;

        foreach (GameObject civ in civilians)
        {
            // Skip civilians whose health has already hit 0
            Health civHealth = civ.GetComponent<Health>();
            if (civHealth != null && civHealth.currentHealth <= 0) continue;

            float dist = Vector3.Distance(transform.position, civ.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                closest = civ;
            }
        }
        return closest;
    }
}

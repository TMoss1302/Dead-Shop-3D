using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class CivilianFlee : MonoBehaviour
{
    [Header("Navigation")]
    public Transform storeSafePoint;
    public float runSpeed = 6.5f;

    [Header("Threat Detection (Optional)")]
    public bool fleeOnZombieProximity = true;
    public float detectionRadius = 12f;
    public LayerMask zombieLayer;

    [Header("Animation")]
    public Animator animator;
    public string speedParam = "Speed";

    private NavMeshAgent agent;
    private bool isFleeing = false;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        // Trigger flee automatically if a zombie enters the detection radius
        if (!isFleeing && fleeOnZombieProximity)
        {
            if (Physics.CheckSphere(transform.position, detectionRadius, zombieLayer))
            {
                RunToStore();
            }
        }

        // Update Animator blend tree or transition parameter
        if (animator != null)
        {
            animator.SetFloat(speedParam, agent.velocity.magnitude);
        }
    }

    // Call this from your bus crash event or trigger zone
    public void RunToStore()
    {
        if (storeSafePoint == null) return;

        isFleeing = true;
        agent.speed = runSpeed;
        agent.isStopped = false;
        agent.SetDestination(storeSafePoint.position);
    }
}

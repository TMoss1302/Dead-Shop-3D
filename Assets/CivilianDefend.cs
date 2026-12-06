using UnityEngine;
using UnityEngine.AI;

public class CivilianDefend : MonoBehaviour
{
    [Header("Defense Setup")]
    public Barricade doorToBarricade; // Assign to at least one civilian
    public Transform weaponStation;   // Defense spot; its blue Z-arrow sets aim direction
    public GameObject weaponInHand;   // Gun/bat child object on the civilian

    [Header("Combat")]
    public float attackRange = 15f;
    public float fireRate = 1.2f;
    public float damage = 25f;
    [Range(10f, 180f)]
    public float fieldOfViewAngle = 60f; // Cone width in front of their facing direction
    public LayerMask zombieLayer;

    private NavMeshAgent agent;
    private bool isArmed = false;
    private float nextFireTime;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        if (weaponInHand != null) weaponInHand.SetActive(false);
    }

    // Call this once the civilian arrives inside StoreSafePoint
    public void BeginDefense()
    {
        if (doorToBarricade != null && !doorToBarricade.isBarricaded)
        {
            doorToBarricade.SetBarricaded(true);
        }

        if (weaponStation != null)
        {
            agent.SetDestination(weaponStation.position);
        }
    }

    void Update()
    {
        // Equip weapon once they reach their assigned defense spot
        if (!isArmed && weaponStation != null && Vector3.Distance(transform.position, weaponStation.position) < 1.2f)
        {
            isArmed = true;
            if (weaponInHand != null) weaponInHand.SetActive(true);
            transform.rotation = weaponStation.rotation; // Lock facing direction to the station
        }

        // Shoot zombies only within their forward firing cone
        if (isArmed && Time.time >= nextFireTime)
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, attackRange, zombieLayer);
            Health validTarget = null;
            float closestDist = Mathf.Infinity;

            // Use the station's forward direction (blue arrow) as the firing lane
            Vector3 guardDirection = weaponStation != null ? weaponStation.forward : transform.forward;
            guardDirection.y = 0f;

            foreach (Collider hit in hits)
            {
                Health zombieHealth = hit.GetComponent<Health>();
                if (zombieHealth != null && zombieHealth.currentHealth > 0)
                {
                    Vector3 dirToZombie = hit.transform.position - transform.position;
                    dirToZombie.y = 0f;

                    // Ignore zombies outside the firing cone
                    float angle = Vector3.Angle(guardDirection, dirToZombie);
                    if (angle <= fieldOfViewAngle * 0.5f)
                    {
                        float dist = dirToZombie.magnitude;
                        if (dist < closestDist)
                        {
                            closestDist = dist;
                            validTarget = zombieHealth;
                        }
                    }
                }
            }

            if (validTarget != null)
            {
                Transform target = validTarget.transform;
                transform.LookAt(new Vector3(target.position.x, transform.position.y, target.position.z));

                validTarget.TakeDamage(damage);
                nextFireTime = Time.time + fireRate;
            }
        }
    }

    // Draws the firing cone in Scene view when a civilian is selected
    void OnDrawGizmosSelected()
    {
        Vector3 forward = weaponStation != null ? weaponStation.forward : transform.forward;
        Vector3 leftEdge = Quaternion.Euler(0, -fieldOfViewAngle * 0.5f, 0) * forward;
        Vector3 rightEdge = Quaternion.Euler(0, fieldOfViewAngle * 0.5f, 0) * forward;

        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(transform.position + Vector3.up, leftEdge * attackRange);
        Gizmos.DrawRay(transform.position + Vector3.up, rightEdge * attackRange);
    }
}

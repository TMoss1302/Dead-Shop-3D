using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshObstacle))]
public class Barricade : MonoBehaviour
{
    public float maxHealth = 100f;
    public GameObject barricadeVisuals; // Boards/props that appear when barricaded
    private float currentHealth;
    private NavMeshObstacle obstacle;
    public bool isBarricaded = false;

    void Awake()
    {
        obstacle = GetComponent<NavMeshObstacle>();
        obstacle.carving = true;
        SetBarricaded(false); // Starts open so civilians can run inside
    }

    public void SetBarricaded(bool state)
    {
        isBarricaded = state;
        currentHealth = maxHealth;
        obstacle.enabled = state;
        if (barricadeVisuals != null) barricadeVisuals.SetActive(state);
    }

    public void TakeDamage(float amount)
    {
        if (!isBarricaded) return;

        currentHealth -= amount;
        if (currentHealth <= 0f)
        {
            BreakBarricade();
        }
    }

    void BreakBarricade()
    {
        isBarricaded = false;
        obstacle.enabled = false; // Opens the NavMesh path for zombies to flood in
        if (barricadeVisuals != null) barricadeVisuals.SetActive(false);
    }
}

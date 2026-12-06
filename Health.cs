using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AI;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("UI Health Bar")]
    public Image healthBarFill;
    public GameObject healthBarCanvas;
    public float barHeightOffset = 2.1f;

    [Header("Animation")]
    public Animator animator;
    public string deathTriggerName = "Die";

    [Header("Events")]
    public UnityEvent onDeath;

    private bool isDead = false;
    private Camera mainCam;

    void Start()
    {
        currentHealth = maxHealth;
        mainCam = Camera.main;

        // Stop Rigidbody from flinging NavMesh characters around
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        // Auto-find HealthBarCanvas and Fill if not assigned
        if (healthBarCanvas == null)
        {
            Transform foundCanvas = transform.Find("HealthBarCanvas");
            if (foundCanvas != null) healthBarCanvas = foundCanvas.gameObject;
        }

        if (healthBarCanvas != null)
        {
            healthBarCanvas.transform.SetParent(transform);
            healthBarCanvas.transform.localPosition = new Vector3(0f, barHeightOffset, 0f);
            healthBarCanvas.transform.localScale = Vector3.one;

            RectTransform canvasRect = healthBarCanvas.GetComponent<RectTransform>();
            if (canvasRect != null) canvasRect.sizeDelta = new Vector2(0.9f, 0.06f);

            foreach (RectTransform child in healthBarCanvas.GetComponentsInChildren<RectTransform>())
            {
                if (child.gameObject != healthBarCanvas)
                {
                    child.anchorMin = Vector2.zero;
                    child.anchorMax = Vector2.one;
                    child.offsetMin = Vector2.zero;
                    child.offsetMax = Vector2.zero;
                    child.localPosition = new Vector3(0f, 0f, child.gameObject.name == "Fill" ? -0.01f : 0f);

                    if (child.gameObject.name == "Fill" && healthBarFill == null)
                    {
                        healthBarFill = child.GetComponent<Image>();
                    }
                }
            }
        }

        UpdateHealthBar();
    }

    void LateUpdate()
    {
        if (healthBarCanvas != null && mainCam != null)
        {
            healthBarCanvas.transform.position = transform.position + Vector3.up * barHeightOffset;
            healthBarCanvas.transform.rotation = mainCam.transform.rotation;
        }
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthBar();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (isDead) return;

        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = currentHealth / maxHealth;
        }
    }

    private void Die()
    {
        isDead = true;

        if (healthBarCanvas != null)
        {
            healthBarCanvas.SetActive(false);
        }

        if (animator != null && !string.IsNullOrEmpty(deathTriggerName))
        {
            animator.SetTrigger(deathTriggerName);
        }

        NavMeshAgent agent = GetComponent<NavMeshAgent>();
        if (agent != null) agent.enabled = false;

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        onDeath?.Invoke();

        Destroy(gameObject, 3f);
    }
}

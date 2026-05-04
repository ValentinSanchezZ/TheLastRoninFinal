using UnityEngine;
using UnityEngine.UI;

public class HealthBarTest : MonoBehaviour
{
    [Header("Life")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth = 100f;

    [Header("UI")]
    [SerializeField] private Slider healthSlider;

    [Header("Test")]
    [SerializeField] private float testAmount = 10f;

    private void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            TakeDamagePlayer(testAmount);
        }

        if (Input.GetKeyDown(KeyCode.Z))
        {
            Heal(testAmount);
        }
    }

    public void TakeDamagePlayer(float amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        UpdateHealthBar();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    private void Die()
    {
        Debug.Log("El jugador muri�");
        
    }
}

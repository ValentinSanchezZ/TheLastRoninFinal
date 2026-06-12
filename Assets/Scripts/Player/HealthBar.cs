using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System;
using UnityEngine.SceneManagement;

public class HealthBarTest : MonoBehaviour
{
    [Header("Life")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth = 100f;

    [Header("UI")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private string sceneName;

    [Header("Test")]
    [SerializeField] private float testAmount = 10f;
    [SerializeField] private Animator animator;

    [Header("Damage Red Player")]
    [SerializeField] private SkinnedMeshRenderer playerRenderer;
    [SerializeField] private Color damageColor = Color.red;
    [SerializeField] private Color originalColor;
    [SerializeField] private PlayerMovement playerMovement;

    // EVENTOS
    public event Action<float> OnPlayerDamaged;
    public event Action OnPlayerDeath;

    private void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();

        playerMovement = GetComponent<PlayerMovement>();

        playerRenderer.material = new Material(playerRenderer.material);
        originalColor = playerRenderer.material.color;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {
            Heal(testAmount);
        }
    }

    public void TakeDamagePlayer(float amount, Vector3 enemyPosition)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        UpdateHealthBar();

        // EVENTO
        OnPlayerDamaged?.Invoke(currentHealth);

        playerMovement.ApplyKnockback(enemyPosition);

        StartCoroutine(DamageFlash());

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

    IEnumerator DamageFlash()
    {
        playerRenderer.material.color = damageColor;

        yield return new WaitForSeconds(0.5f);

        playerRenderer.material.color = originalColor;
    }

    private void Die()
    {
        StartCoroutine(DeathCoroutine());
    }

    private IEnumerator DeathCoroutine()
{
    animator.SetTrigger("die");

    OnPlayerDeath?.Invoke();

    yield return new WaitForSeconds(2f);

    Cursor.visible = true;
    Cursor.lockState = CursorLockMode.None;
    SceneManager.LoadScene(sceneName);
}
}
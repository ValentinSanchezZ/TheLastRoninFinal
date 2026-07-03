using UnityEngine;
using UnityEngine.UI;
using UnityEngine.VFX;
using System.Collections;
using System;
using UnityEngine.SceneManagement;
using TheLastRonin.Player;


namespace TheLastRonin.UI
{


    public class HealthBarTest : MonoBehaviour
    {
        [Header("Life")]
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float currentHealth = 100f;

        [Header("UI")]
        [SerializeField] private Slider healthSlider;
        [SerializeField] private string sceneName;
        [SerializeField] private GameObject losesceen;
        [Header("Test")]
        [SerializeField] private float testAmount = 10f;
        [SerializeField] private Animator animator;

        [Header("Damage Red Player")]
        [SerializeField] private SkinnedMeshRenderer playerRenderer;
        [SerializeField] private Color damageColor = Color.red;
        [SerializeField] private Color originalColor;
        [SerializeField] private PlayerMovement playerMovement;
        [SerializeField] private VisualEffect damageVFX;

        // EVENTOS
        public event Action<float> OnPlayerDamaged;
        public event Action OnPlayerDeath;

        private void Start()
        {
            currentHealth = maxHealth;
            UpdateHealthBar();

            // Asignación automática de componentes para evitar errores en el Inspector
            if (playerMovement == null)
            {
                playerMovement = GetComponent<PlayerMovement>();
            }

            // --- SOLUCIÓN AL ERROR DE ASIGNACIÓN ---
            if (playerRenderer == null)
            {
                // Busca el SkinnedMeshRenderer en este objeto o en los hijos del personaje
                playerRenderer = GetComponentInChildren<SkinnedMeshRenderer>();
            }

            // Verificación final de seguridad antes de clonar el material
            if (playerRenderer != null)
            {
                playerRenderer.material = new Material(playerRenderer.material);
                originalColor = playerRenderer.material.color;
            }
            else
            {
                Debug.LogError($"[HealthBarTest] No se encontró ningún SkinnedMeshRenderer en {gameObject.name} ni en sus hijos. Por favor, asígnalo manualmente en el Inspector.", this);
            }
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
            if (animator != null)
                animator.SetTrigger("damage");
            currentHealth -= amount;
            currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
            if (damageVFX != null)
            {
                damageVFX.Play();
            }

            UpdateHealthBar();

            // EVENTO
            OnPlayerDamaged?.Invoke(currentHealth);

            if (playerMovement != null)
            {
                playerMovement.ApplyKnockback(enemyPosition);
            }

            // Solo hace el flash si el renderer existe
            if (playerRenderer != null)
            {
                StartCoroutine(DamageFlash());
            }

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
            if (animator != null)
            {
                animator.SetTrigger("die");
            }

            OnPlayerDeath?.Invoke();

            yield return new WaitForSeconds(2f);

            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;

            if (!string.IsNullOrEmpty(sceneName))
            {
                // SceneManager.LoadScene(sceneName);
                losesceen.SetActive(true);
            }
            else
            {
                Debug.LogError("[HealthBarTest] Falta escribir el nombre de la escena (sceneName) en el Inspector para poder reiniciar.");
            }
        }
    }
}
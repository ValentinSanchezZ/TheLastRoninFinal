using UnityEngine;
using UnityEngine.UI;
using UnityEngine.VFX;
using System.Collections;
using System;
using UnityEngine.SceneManagement;
using TheLastRonin.Player;

namespace TheLastRonin.UI
{
    // agrege en vez de usar dentro de una escena hice por escena tanto por derrota y victoria 
    public class HealthBarTest : MonoBehaviour
    {
        [Header("Life")]
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float currentHealth = 100f;

        // Acceso controlado a la salud para otros sistemas del juego.
        public float CurrentHealth
        {
            get { return currentHealth; }
            private set { currentHealth = Mathf.Clamp(value, 0f, MaxHealth); }
        }

        public float MaxHealth
        {
            get { return maxHealth; }
            private set { maxHealth = Mathf.Max(0f, value); }
        }

        [Header("UI & Escenas")]
        [SerializeField] private Slider healthSlider;

        
        [Tooltip("Escribe el nombre EXACTO de tu escena de Derrota")]
        [SerializeField] private string escenaDerrota;

        [Tooltip("Escribe el nombre EXACTO de tu escena de Victoria")]
        [SerializeField] private string escenaVictoria;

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

            if (playerMovement == null)
            {
                playerMovement = GetComponent<PlayerMovement>();
            }

            if (playerRenderer == null)
            {
                playerRenderer = GetComponentInChildren<SkinnedMeshRenderer>();
            }

            if (playerRenderer != null)
            {
                playerRenderer.material = new Material(playerRenderer.material);
                originalColor = playerRenderer.material.color;
            }
            else
            {
                Debug.LogError($"[HealthBarTest] No se encontró ningún SkinnedMeshRenderer en {gameObject.name} ni en sus hijos.", this);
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

            CurrentHealth -= amount;

            if (damageVFX != null)
            {
                damageVFX.Play();
            }

            UpdateHealthBar();

            OnPlayerDamaged?.Invoke(CurrentHealth);

            if (playerMovement != null)
            {
                playerMovement.ApplyKnockback(enemyPosition);
            }

            if (playerRenderer != null)
            {
                StartCoroutine(DamageFlash());
            }

            if (CurrentHealth <= 0)
            {
                Die();
            }
        }

        public void Heal(float amount)
        {
            CurrentHealth += amount;
            UpdateHealthBar();
        }

        private void UpdateHealthBar()
        {
            if (healthSlider != null)
            {
                healthSlider.maxValue = MaxHealth;
                healthSlider.value = CurrentHealth;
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

        // --- CORRUTINA DE MUERTE (LLEVA A DERROTA) ---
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

            if (!string.IsNullOrEmpty(escenaDerrota))
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(escenaDerrota);
            }
            else
            {
                Debug.LogError("[HealthBarTest] Falta el nombre de 'escenaDerrota' en el Inspector.");
            }
        }

        // --- FUNCIÓN PÚBLICA PARA GANAR (LLEVA A VICTORIA) ---
        // Puedes llamar a esta función desde el script del jefe final, un cofre o el NPC de los acertijos
        public void GanarJuego()
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;

            if (!string.IsNullOrEmpty(escenaVictoria))
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(escenaVictoria);
            }
            else
            {
                Debug.LogError("[HealthBarTest] Falta el nombre de 'escenaVictoria' en el Inspector.");
            }
        }
    }
}

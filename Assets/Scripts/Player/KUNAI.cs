using UnityEngine;

namespace TheLastRonin.Combat
{
public class KUNAI : MonoBehaviour
{
    [SerializeField] private float lifeTime = 5f;
    [SerializeField] private float damageAmount = 2f;

    [SerializeField] private AudioClip worldImpactSound;
    [SerializeField] private AudioClip enemyImpactSound;
    [SerializeField] private AudioSource audioSource;

    [Header("Partículas")]
    [SerializeField] private GameObject hitParticles;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // --- EVITAR EL ERROR DE CLOSESTPOINT ---
        Vector3 hitPosition;

        if (other is MeshCollider meshCollider && !meshCollider.convex)
        {
            hitPosition = other.bounds.ClosestPoint(transform.position);
        }
        else
        {
            hitPosition = other.ClosestPoint(transform.position);
        }
        // ----------------------------------------

        Vector3 direction = (transform.position - other.transform.position).normalized;
        hitPosition += direction * 0.1f;

        // ENEMIGO
        if (other.CompareTag("Enemy"))
        {
            // Reproduce el sonido en la posición del impacto y sobrevive a la destrucción del Kunai
            if (enemyImpactSound != null)
            {
                AudioSource.PlayClipAtPoint(enemyImpactSound, hitPosition, audioSource ? audioSource.volume : 1f);
            }

            other.SendMessage(
                "TakeDamage",
                damageAmount,
                SendMessageOptions.DontRequireReceiver
            );

            SpawnParticles(hitPosition);
            Destroy(gameObject);
        }

        // MUNDO (Revisá que en Unity el tag sea exactamente "world" en minúscula)
        if (other.CompareTag("world"))
        {
            // Reproduce el sonido en la posición del impacto y sobrevive a la destrucción del Kunai
            if (worldImpactSound != null)
            {
                AudioSource.PlayClipAtPoint(worldImpactSound, hitPosition, audioSource ? audioSource.volume : 1f);
            }

            SpawnParticles(hitPosition);
            Destroy(gameObject);
        }
    }

    // Método auxiliar para no repetir código de partículas
    private void SpawnParticles(Vector3 position)
    {
        if (hitParticles != null)
        {
            GameObject effect = Instantiate(hitParticles, position, Quaternion.identity);
            Destroy(effect, 2f);
        }
    }
}
}
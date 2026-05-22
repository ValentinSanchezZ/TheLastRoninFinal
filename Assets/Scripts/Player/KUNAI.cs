using UnityEngine;


public class KUNAI : MonoBehaviour
{
    [SerializeField] private float lifeTime = 5f;
    [SerializeField] private float damageAmount = 2f;

    [Header("Partículas")]
    [SerializeField] private GameObject hitParticles;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // POSICIÓN DEL IMPACTO
        Vector3 hitPosition = other.ClosestPoint(transform.position);

        Vector3 direction =
        (transform.position - other.transform.position).normalized;

        // Empuja la particula fuera de la pared
        hitPosition += direction * 0.1f;

        // ENEMIGO
        if (other.CompareTag("Enemy"))
        {
            other.SendMessage(
                "TakeDamage",
                damageAmount,
                SendMessageOptions.DontRequireReceiver
            );

            // PARTICULAS
            if (hitParticles != null)
         {
            GameObject effect = Instantiate(
            hitParticles,
            hitPosition,
            Quaternion.identity );

             Destroy(effect, 2f);
            }

            Destroy(gameObject);
        }

        // MUNDO
        if (other.CompareTag("world"))
        {
            // PARTICULAS
            if (hitParticles != null)
            {
                Instantiate(
                    hitParticles,
                    hitPosition,
                    Quaternion.identity
                );
            }

            Destroy(gameObject);
        }
    }
}
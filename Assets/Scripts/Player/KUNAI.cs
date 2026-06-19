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
        // --- EVITAR EL ERROR DE CLOSESTPOINT ---
        Vector3 hitPosition;

        // Si es un MeshCollider y NO es convexo, usamos bounds.ClosestPoint para evitar el crash
        if (other is MeshCollider meshCollider && !meshCollider.convex)
        {
            hitPosition = other.bounds.ClosestPoint(transform.position);
        }
        else
        {
            // Para Box, Sphere, Capsule o Mesh Convexo, usamos el método óptimo
            hitPosition = other.ClosestPoint(transform.position);
        }
        // ----------------------------------------

        // Dirección para empujar la partícula fuera de la pared
        Vector3 direction = (transform.position - other.transform.position).normalized;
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
                    Quaternion.identity
                );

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
                GameObject effect = Instantiate(
                    hitParticles,
                    hitPosition,
                    Quaternion.identity
                );
                
                // Nota: Añadido Destroy para que las partículas del mundo no se queden infinitamente en la escena
                Destroy(effect, 2f); 
            }

            Destroy(gameObject);
        }
    }
}
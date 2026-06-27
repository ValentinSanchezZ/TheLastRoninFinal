using UnityEngine;
using TheLastRonin.UI;
//Hecho por Valentin Sanchez

namespace TheLastRonin.Enemies.Combat
{
public class HandDamage : MonoBehaviour
{
    [SerializeField] private float damage = 10f;
    [SerializeField] private float knockbackForce = 10f;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        HealthBarTest health = other.GetComponentInParent<HealthBarTest>();

        if (health != null)
        {
            health.TakeDamagePlayer(damage, transform.position);
        }

        Rigidbody rb = other.attachedRigidbody;

        if (rb != null)
        {
            Vector3 direction = (other.transform.position - transform.position).normalized;
            direction.y = 0;

            rb.AddForce(direction * knockbackForce, ForceMode.Impulse);
        }
    }
}
}

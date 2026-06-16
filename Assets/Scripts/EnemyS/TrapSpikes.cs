using UnityEngine;
using System;

public class TrapSpikes : MonoBehaviour
{
    [SerializeField] private float damageTrap = 10f;

    // EVENTO
    public static event Action OnTrapTriggered;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && other is CapsuleCollider)
        {
            // EVENTO
            OnTrapTriggered?.Invoke();

            HealthBarTest health = other.GetComponent<HealthBarTest>();

            if (health != null)
            {
                health.TakeDamagePlayer(damageTrap, transform.position);
            }
        }
    }
}




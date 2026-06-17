using UnityEngine;
using System;

public class TrapSpikes : MonoBehaviour
{
    [SerializeField] private float damageTrap = 10f;

    // EVENTO
    public static event Action OnTrapTriggered;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("PlayerHitbox"))
    {
        OnTrapTriggered?.Invoke();

        HealthBarTest health = other.GetComponentInParent<HealthBarTest>();

        if (health != null)
        {
            health.TakeDamagePlayer(damageTrap, transform.position);
        }
    }
    }
}




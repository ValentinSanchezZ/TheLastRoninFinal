using UnityEngine;

public class TrapSpikes : MonoBehaviour
{

    [SerializeField] private float damageTrap = 10f;


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && other is CapsuleCollider)
        {
            HealthBarTest health = other.GetComponent<HealthBarTest>();

        if (health != null)
        {
            health.TakeDamagePlayer(damageTrap, transform.position);
        }
           
        }   
    }
    }


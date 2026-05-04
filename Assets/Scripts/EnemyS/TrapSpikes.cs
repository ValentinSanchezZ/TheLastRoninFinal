using UnityEngine;

public class TrapSpikes : MonoBehaviour
{

    [SerializeField] private float damageTrap = 10f;


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && other is CapsuleCollider)
        {
            other.SendMessage("TakeDamagePlayer", damageTrap, SendMessageOptions.DontRequireReceiver);
           
        }   
    }
    }


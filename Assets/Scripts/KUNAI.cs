using UnityEngine;

public class KUNAI : MonoBehaviour
{
    [SerializeField] private float lifeTime = 5f;
    [SerializeField] private float damageAmount = 2f;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.SendMessage("TakeDamage", damageAmount, SendMessageOptions.DontRequireReceiver);
            Destroy(gameObject);
        }   
   
        if (other.CompareTag("world"))
        {
            Destroy(gameObject);
        }
    }
}

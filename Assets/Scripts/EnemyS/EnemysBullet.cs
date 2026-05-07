using System.Diagnostics;
using UnityEngine;

public class EnemysBullet : MonoBehaviour
{
    [SerializeField] private float speed = 15f;
    [SerializeField] private float damageEnemy = 5f;
    
    private Vector3 moveDirection;

    public void Setup(Vector3 direction)
    {
        this.moveDirection = direction;
        Destroy(gameObject, 3f);
    }

    void Update()
    {
        transform.position += moveDirection * speed * Time.deltaTime;
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            HealthBarTest health = other.GetComponent<HealthBarTest>();
            Destroy(gameObject);

        if (health != null)
        {
            health.TakeDamagePlayer(damageEnemy, transform.position);
        }
        }   
   
        if (other.CompareTag("world"))
        {
            Destroy(gameObject);
        }
    }
}


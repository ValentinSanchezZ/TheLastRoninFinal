using UnityEngine;
using TheLastRonin.UI;
//Hecho por Valentin Sanchez y Guido Barberinni

namespace TheLastRonin.Enemies.Combat
{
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
         UnityEngine.Debug.Log("Choqué con: " + other.name);
         
        if (other.CompareTag("Player"))
        {
            UnityEngine.Debug.Log("Golpeé al player");
           HealthBarTest health = other.GetComponentInParent<HealthBarTest>();
          

        if (health != null)
        {
            UnityEngine.Debug.Log("Encontré HealthBar");
            health.TakeDamagePlayer(damageEnemy, transform.position);
        }
        }   
   
        if (other.CompareTag("world"))
        {
            Destroy(gameObject);
        }
    }
}
}


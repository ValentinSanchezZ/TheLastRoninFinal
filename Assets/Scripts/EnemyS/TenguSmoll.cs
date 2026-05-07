using UnityEngine;

public class TenguSmoll : MonoBehaviour
{
    [SerializeField] public float health = 1f;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float damageEnemy = 5f;

    [Header("Referencia (se asigna al nacer)")]
    [SerializeField] public Transform player; 

  void Update()
    {
        // ESTO ES LO NUEVO:
        if (health <= 0) 
        {
            Destroy(gameObject);
            return; 
        }

        // Esto hace que te persigan
        if (player != null)
        {
            MoverHaciaJugador();
        }
    }
    void MoverHaciaJugador()
    {
        // Dirección hacia el jugador
        Vector3 direction = (player.position - transform.position).normalized;

        if (direction != Vector3.zero)
        {
            // Mirar hacia la dirección del movimiento
            transform.forward = direction;
            
            // Moverse físicamente
            transform.position += direction * moveSpeed * Time.deltaTime;
        }
    }

    // Esta es la función que debes llamar desde tu script de ataque/bala
    public void TakeDamage(float damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
     private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            HealthBarTest health = other.GetComponent<HealthBarTest>();

        if (health != null)
        {
            health.TakeDamagePlayer(damageEnemy, transform.position);
        }
        }  
    }
}
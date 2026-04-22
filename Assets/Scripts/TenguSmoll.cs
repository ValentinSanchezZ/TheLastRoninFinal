using UnityEngine;

public class TenguSmoll : MonoBehaviour
{
    public float health = 1f;
    public float moveSpeed = 4f;

    [Header("Referencia (se asigna al nacer)")]
    public Transform player; 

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
        direction.y = 0; // Para que no "vuele" si el jugador salta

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
}
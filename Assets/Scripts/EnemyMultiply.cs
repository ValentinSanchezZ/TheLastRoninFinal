using UnityEngine;

public class EnemyMultiply : MonoBehaviour
{
    public float health = 20f;

    [Header("Configuración de División")]
    public GameObject tenguSmollPrefab; 
    private int splitCount = 5; 
    public float spawnOffset = 0.5f; 

    [Header("Referencia al jugador")]
    public Transform player; // Asegúrate de arrastrar al Player aquí en el Inspector
    public float lookSpeed = 5f;

    private Rigidbody rb;
    private bool isDead = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // Congelar posición y rotaciones X/Z para que solo gire en Y
        rb.constraints = RigidbodyConstraints.FreezePosition | 
                         RigidbodyConstraints.FreezeRotationX | 
                         RigidbodyConstraints.FreezeRotationZ;
    }

    void Update()
    {
        // ESTO ES LO NUEVO:
        // Si cambias la vida a 0 en el Inspector, el enemigo morirá solo
        if (!isDead && health <= 0) 
        {
            Die();
            return; 
        }

        // Esto hace que gire
        if (!isDead) LookAtPlayer();
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;
        health -= damage;
        if (health <= 0) Die();
    }

    void Die()
    {
        isDead = true; 
        Split(); 
        Destroy(gameObject); 
    }

    void Split()
    {
        if (tenguSmollPrefab == null) return;

        for (int i = 0; i < splitCount; i++)
        {
            Vector3 spawnPos = transform.position + new Vector3(
                Random.Range(-spawnOffset, spawnOffset),
                0.1f, 
                Random.Range(-spawnOffset, spawnOffset)
            );

            GameObject newEnemy = Instantiate(tenguSmollPrefab, spawnPos, Quaternion.identity);

            // IMPORTANTE: Aquí pasamos los datos al pequeño
            TenguSmoll smollScript = newEnemy.GetComponent<TenguSmoll>();
            if (smollScript != null)
            {
                smollScript.player = this.player; // Le pasa el Transform del jugador
                smollScript.health = 1f;         // Le pone 1 de vida
            }
        }
    }

    void LookAtPlayer()
    {
        if (player == null) return;
        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0;
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, lookSpeed * Time.deltaTime);
        }
    }
}
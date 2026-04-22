using UnityEngine;

public class EnemyMultiply : MonoBehaviour
{
    public float health = 20f;

    [Header("División")]
    public GameObject tenguSmollPrefab;
    public int splitCount = 3;
    public float spawnOffset = 0.5f;
    public float tenguSmollHealth = 5f;

    [Header("Referencia al jugador")]
    public Transform player;
    public float lookSpeed = 5f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // Evita que el Rigidbody se mueva por fuerzas físicas
        rb.constraints = RigidbodyConstraints.FreezePositionX |
                         RigidbodyConstraints.FreezePositionZ |
                         RigidbodyConstraints.FreezePositionY; 
        // Solo permitimos rotar en Y
        rb.constraints |= RigidbodyConstraints.FreezeRotationX |
                          RigidbodyConstraints.FreezeRotationZ;
    }

    void Update()
    {
        LookAtPlayer();
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        if (health <= 0) Die();
    }

    void Die()
    {
        Split();
        Destroy(gameObject);
    }

    void Split()
    {
        if (tenguSmollPrefab == null) return;

        for (int i = 0; i < splitCount; i++)
        {
            Vector3 randomOffset = new Vector3(
                Random.Range(-spawnOffset, spawnOffset),
                0,
                Random.Range(-spawnOffset, spawnOffset)
            );

            GameObject newEnemy = Instantiate(
                tenguSmollPrefab,
                transform.position + randomOffset,
                Quaternion.identity
            );

            TenguSmoll smollScript = newEnemy.GetComponent<TenguSmoll>();
            if (smollScript != null)
            {
                smollScript.health = tenguSmollHealth;
            }
        }
    }

    // 👀 Solo rotación con Rigidbody
    void LookAtPlayer()
    {
        if (player == null) return;

        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, lookSpeed * Time.deltaTime));
        }
    }
}

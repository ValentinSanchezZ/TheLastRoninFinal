using UnityEngine;
using System;

public class EnemyMultiply : MonoBehaviour
{
    public float health = 10f;

    [SerializeField] private GameObject tenguSmollPrefab;
    [SerializeField] private int splitCount = 3;
    [SerializeField] private float moveSpeed = 2.2f;
    [SerializeField] private float spawnOffset = 0.5f;
    [SerializeField] private Transform target;
    [SerializeField] private float lookSpeed = 5f;

    private bool isDead = false;

    [SerializeField] private float damageEnemy = 15f;

    // EVENTOS
    public static event Action OnEnemySplit;
    public static event Action OnEnemyMultiplyDeath;

    void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");

        if (player != null)
        {
            target = player.transform;
        }
    }

    void Update()
    {
        if (target != null)
        {
            MoverHaciaJugador();
        }

        if (!isDead && health <= 0)
        {
            Die();
            return;
        }

        if (!isDead)
        {
            LookAtPlayer();
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        health -= damage;

        if (health <= 0)
        {
            Die();
        }
    }

    void MoverHaciaJugador()
    {
        Vector3 direction = (target.position - transform.position).normalized;

        if (direction != Vector3.zero)
        {
            transform.forward = direction;
            transform.position += direction * moveSpeed * Time.deltaTime;
        }
    }

    void Die()
    {
        isDead = true;

        // EVENTO
        OnEnemyMultiplyDeath?.Invoke();

        Split();

        Destroy(gameObject);
    }

    void Split()
    {
        // EVENTO
        OnEnemySplit?.Invoke();

        if (tenguSmollPrefab == null) return;

        for (int i = 0; i < splitCount; i++)
        {
            Vector3 spawnPos = transform.position + new Vector3(
                UnityEngine.Random.Range(-spawnOffset, spawnOffset),
                0.1f,
                UnityEngine.Random.Range(-spawnOffset, spawnOffset)
            );

            GameObject newEnemy = Instantiate(tenguSmollPrefab, spawnPos, Quaternion.identity);

            TenguSmoll smollScript = newEnemy.GetComponent<TenguSmoll>();

            if (smollScript != null)
            {
                smollScript.player = this.target;
                smollScript.health = 1f;
            }
        }
    }

    void LookAtPlayer()
    {
        if (target == null) return;

        Vector3 direction = (target.position - transform.position).normalized;

        direction.y = 0;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                lookSpeed * Time.deltaTime
            );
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
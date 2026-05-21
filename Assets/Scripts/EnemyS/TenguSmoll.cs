using UnityEngine;
using System;

public class TenguSmoll : MonoBehaviour
{
    [SerializeField] public float health = 1f;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float damageEnemy = 5f;

    [Header("Referencia (se asigna al nacer)")]
    [SerializeField] public Transform player;

    // EVENTO
    public static event Action OnEnemyDeath;

    void Update()
    {
        if (health <= 0)
        {
            OnEnemyDeath?.Invoke();
            Destroy(gameObject);
            return;
        }

        if (player != null)
        {
            MoverHaciaJugador();
        }
    }

    void MoverHaciaJugador()
    {
        Vector3 direction = (player.position - transform.position).normalized;

        if (direction != Vector3.zero)
        {
            transform.forward = direction;
            transform.position += direction * moveSpeed * Time.deltaTime;
        }
    }

    public void TakeDamage(float damage)
    {
        health -= damage;

        if (health <= 0)
        {
            OnEnemyDeath?.Invoke();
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
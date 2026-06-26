using UnityEngine;
using System;
using TheLastRonin.Enemies.Core;
using TheLastRonin.UI;

namespace TheLastRonin.Enemies.Types
{
public class TenguSmoll : EnemyBase
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float damageEnemy = 5f;

    [Header("Referencia (se asigna al nacer)")]
    [SerializeField] public Transform player;

    // EVENTO
    void Muerte()
    {
        Die();
    }

    void Update()
    {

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
}
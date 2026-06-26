using UnityEngine;
using System;
using TheLastRonin.Enemies.Core;
using TheLastRonin.UI;

namespace TheLastRonin.Enemies.Types
{
public class EnemyMultiply : EnemyBase
{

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

    protected override void Start()
    {
        base.Start();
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

        if (!isDead)
        {
            LookAtPlayer();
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

    protected override void Die()
    {
        if (isDead) return;

        isDead = true;

        OnEnemyMultiplyDeath?.Invoke();

        Split();

        base.Die();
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
                smollScript.SetHealth(1f);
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
}
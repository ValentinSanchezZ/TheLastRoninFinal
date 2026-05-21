using UnityEngine;
using System;

public class EnemyShooter : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float shootRange = 10f;
    [SerializeField] private float fireRate = 1f;
    [SerializeField] private float lastShootTime = 0f;
    [SerializeField] private GameObject EnemyBullet;
    [SerializeField] private Transform firePoint;

    public float health = 10f;

    // EVENTOS
    public static event Action OnEnemyShooterDeath;
    public static event Action OnEnemyShoot;

    void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");

        if (player != null)
        {
            target = player.transform.Find("TargetPoint");
        }
    }

    void Update()
    {
        float distance = Vector3.Distance(transform.position, target.position);

        if (distance <= shootRange)
        {
            LookAtTarget();
            TryShoot();
        }
    }

    void LookAtTarget()
    {
        Vector3 direction = (target.position - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = lookRotation;
    }

    public void TakeDamage(float damage)
    {
        health -= damage;

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        OnEnemyShooterDeath?.Invoke();

        Destroy(gameObject);
    }

    void TryShoot()
    {
        if (Time.time >= lastShootTime + fireRate)
        {
            Shoot();
            lastShootTime = Time.time;
        }
    }

    void Shoot()
    {
        if (Time.time < lastShootTime + fireRate) return;

        lastShootTime = Time.time;

        // EVENTO
        OnEnemyShoot?.Invoke();

        GameObject projectile = Instantiate(
            EnemyBullet,
            firePoint.position,
            firePoint.rotation
        );

        EnemysBullet bulletScript = projectile.GetComponent<EnemysBullet>();

        if (bulletScript != null)
        {
            Vector3 shootDirection = (target.position - firePoint.position).normalized;
            bulletScript.Setup(shootDirection);
        }
    }
}
using UnityEngine;
using System;
using TheLastRonin.Enemies.Core;
using TheLastRonin.Enemies.Combat;
//Hecho por Valentin Sanchez y Guido Barberinni

namespace TheLastRonin.Enemies.Types
{
public class EnemyShooter : EnemyBase
{
    [SerializeField] private Transform target;
    [SerializeField] private float shootRange = 10f;
    [SerializeField] private float fireRate = 1f;
    [SerializeField] private float lastShootTime = 0f;
    [SerializeField] private GameObject enemyBullet;
    [SerializeField] private Transform firePoint;

    // EVENTOS
    public static event Action OnEnemyShooterDeath;
    public static event Action OnEnemyShoot;

    protected override void Start()
{
    base.Start();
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
            enemyBullet,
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
}
using UnityEngine;
using System;
using UnityEngine.VFX;
//Hecho por Valentin Sanchez

namespace TheLastRonin.Enemies.Core
{
public abstract class EnemyBase : MonoBehaviour
{
    [SerializeField] protected float health;

    [Header("Partículas")]
    [SerializeField] private GameObject spawnParticles;
    [SerializeField] private GameObject deathParticles;

    [Header("VFX")]
    [SerializeField] private VisualEffect hitVFX;

    public static event Action OnAnyEnemyDeath;

    protected virtual void Awake()
{
    hitVFX = GetComponentInChildren<VisualEffect>();
}

     protected virtual void Start()
    {
        // Partículas al aparecer
        if (spawnParticles != null)
        {
            Instantiate(
                spawnParticles,
                transform.position,
                Quaternion.identity
            );
        }
    }
    public virtual void TakeDamage(float damage)
    {
        health -= damage;

         if (hitVFX != null)
        {
            hitVFX.Reinit();
            hitVFX.Play();
        }

        if (health <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        // Partículas al morir
        if (deathParticles != null)
        {
            Instantiate(
                deathParticles,
                transform.position,
                Quaternion.identity
            );
        }

        OnAnyEnemyDeath?.Invoke();

        Destroy(gameObject);
    }

    public void SetHealth(float newHealth)
{
    health = newHealth;
}
}
}

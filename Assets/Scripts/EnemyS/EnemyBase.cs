using UnityEngine;
using System;

public abstract class EnemyBase : MonoBehaviour
{
    [SerializeField] protected float health;

    public static event Action OnAnyEnemyDeath;

    public virtual void TakeDamage(float damage)
    {
        health -= damage;

        if (health <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        OnAnyEnemyDeath?.Invoke();

        Destroy(gameObject);
    }

    public void SetHealth(float newHealth)
{
    health = newHealth;
}
}

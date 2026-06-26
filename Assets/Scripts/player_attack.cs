using UnityEngine;
using TheLastRonin.Enemies.Core;
public class player_attack : MonoBehaviour
{
  [SerializeField]  float damage =1f;




    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<EnemyBase>(out EnemyBase enemy))
        {
            Ataque (enemy);
        }
    }
    private void Ataque(EnemyBase enemy)
    {
        enemy.TakeDamage(damage);
    }
}

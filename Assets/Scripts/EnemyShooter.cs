using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
   



    public Transform target;
    public float shootRange = 10f;
    public float fireRate = 1f;

    private float lastShootTime = 0f;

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
        Debug.Log("Disparo!");
        // Acá instanciás la bala o haces el ataque
    }
}


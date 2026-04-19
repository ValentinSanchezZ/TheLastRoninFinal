using UnityEngine;

public class CHUTER : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject projectilePrefab;

    [Header("Configuración")]
    [SerializeField] private float shootForce = 20f;
    [SerializeField] private float fireRate = 0.2f;

    private float lastShootTime;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        if (Time.time < lastShootTime + fireRate) return;

        lastShootTime = Time.time;

        GameObject projectile = Instantiate(
            projectilePrefab,
            firePoint.position,
            firePoint.rotation
        );

        Rigidbody rb = projectile.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = firePoint.forward * shootForce;
        }
    }
}

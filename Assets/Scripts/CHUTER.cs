using UnityEngine;

public class CHUTER : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private CamaraRaycast camRay;

    [Header("Datos")]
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
        lastShootTime = Time.time;

    Vector3 direction = (camRay.hitPoint - firePoint.position).normalized;

    GameObject projectile = Instantiate(
        projectilePrefab,
        firePoint.position,
        Quaternion.LookRotation(direction) 
    );

    Rigidbody rb = projectile.GetComponent<Rigidbody>();

    if (rb != null)
    {
        rb.linearVelocity = direction * shootForce;
    }
    }
}

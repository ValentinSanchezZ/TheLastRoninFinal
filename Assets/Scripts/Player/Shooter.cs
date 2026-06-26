using UnityEngine;
using TheLastRonin.Player;
using TheLastRonin.CameraRaycast;

namespace TheLastRonin.Combat
{
    
public class Shooter : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private CamaraRaycast camRay;
    [SerializeField]private Animator animator;

    [Header("Datos")]
    [SerializeField] private float shootForce = 20f;
    [SerializeField] private PlayerController _playerController;
    [SerializeField] private float lastShootTime;

    void Start()
    {
        animator = GetComponent<Animator>();
        _playerController = GetComponent<PlayerController>();
    }

    private void Update()
    {
        if (_playerController.puedeDisparar && Input.GetMouseButtonDown(0))
        {
            Shoot();

        }
    }

    private void Shoot()
{
    animator.SetTrigger("fire_kunai");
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
}

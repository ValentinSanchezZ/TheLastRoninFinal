using UnityEngine;
using TheLastRonin.Player;
using TheLastRonin.CameraRaycast;
//Hecho por Valentin Sanchez y Guido Barberinni

namespace TheLastRonin.Combat
{

    public class Shooter : MonoBehaviour
    {
        private bool canattack;
        [Header("Referencias")]
        [SerializeField] private Transform firePoint;
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private CamaraRaycast camRay;
        [SerializeField] private Animator animator;

        [Header("Datos")]
        [SerializeField] private float shootForce = 20f;
        [SerializeField] private PlayerController playerController;
        [SerializeField] private float lastShootTime;

        void Start()
        {
            canattack = true;
            animator = GetComponent<Animator>();
            playerController = GetComponent<PlayerController>();
        }

        private void Update()
        {
            if (playerController.puedeDisparar && Input.GetMouseButtonDown(0)&&canattack)
            {
                Shoot();

            }
        }

        private void Shoot()
        {canattack = false;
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
        public void Attackfromanimation()
        {
            canattack = true;
        }
}
}

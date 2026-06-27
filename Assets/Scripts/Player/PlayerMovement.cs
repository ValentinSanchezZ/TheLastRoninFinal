using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
//Hecho por Valentin Sanchez


namespace TheLastRonin.Player
{
    

public class PlayerMovement : MonoBehaviour
{
    [Header("Configuracion de Datos")]
    [SerializeField] private float movSpeed = 4.0f;
    [SerializeField] private float jumpForce = 10.0f;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private Animator animator;

    [Header("Configuracion de Salto")]
    [SerializeField] private Transform groundCheck; 
    [SerializeField] private float groundDistance = 0.4f; 
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private bool isGrounded;

    [Header("Configuracion de Plataformeo")]
    [SerializeField] private LayerMask platformMask;
    [SerializeField] private bool onPlatform;
    [SerializeField] private Transform platformCheck; 
    [SerializeField] private RaycastHit hit;

    [Header("Configuracion de Inputs")]
    [SerializeField] private InputActionReference moveAction; 
    [SerializeField] private InputActionReference jumpAction;

    [Header("Configuracion de Camara")]
    [SerializeField] private CinemachineCamera freeLookCam;
    [SerializeField] private Transform camaraMovement;
    Vector2 moveDirecton;

    [Header("Knockback de daño")]
    [SerializeField] private float knockbackForce = 25f;
    [SerializeField] private float knockbackDuration = 0.5f;
    [SerializeField] private bool isKnocked;
    [SerializeField] private float knockbackTimer;

    void Start()
    {
        jumpAction.action.Enable();
        moveAction.action.Enable(); 
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false; 
        playerController = GetComponent<PlayerController>();

        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void Update()
    { 
        isGrounded = Physics.Raycast(groundCheck.position, Vector3.down, groundDistance, groundMask);
        moveDirecton = moveAction.action.ReadValue<Vector2>();
        
        onPlatform = Physics.Raycast(platformCheck.position, Vector3.down, out hit, groundDistance, platformMask);

        //emparentar a las plataformas
        if (onPlatform)
        {
            if (transform.parent != hit.collider.transform)
            {
                transform.SetParent(hit.collider.transform, true);
            }
        }
        else if (transform.parent != null)
        {
            transform.SetParent(null);
        }

        // Rotación orientada a la cámara
        if (playerController.puedeMoverCamara)
        {
            RotarCamara();
        }
        

        // Reset de velocidad horizontal si no hay input
        if (!isKnocked && moveDirecton == Vector2.zero && (isGrounded || onPlatform))
        {
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0); 
        }
        
        // Dash e Inputs
        if ( playerController.desbloqueoDash && Input.GetKey(KeyCode.LeftShift)) Dash();
        else ResetSpeed();

        if (playerController.puedeSaltar && jumpAction.action.WasPerformedThisFrame() && (isGrounded || onPlatform))
        {
            Jump();
        }

        //el knockback 
        if (isKnocked)
        {
            knockbackTimer -= Time.deltaTime;

            if (knockbackTimer <= 0)
            {
                isKnocked = false;
            }
        }
    }
    private void RotarCamara()
    {
        float targetAngle = camaraMovement.eulerAngles.y;
        Quaternion targetRotation = Quaternion.Euler(0, targetAngle, 0);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, 10f * Time.deltaTime);
    }
    

    private void FixedUpdate()
    {
        if (!playerController.puedeMoverse)
    {animator.SetBool("iswalking", false);
        rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
        return; 
    }
        bool isMoving = moveDirecton.sqrMagnitude > 0.01f && (isGrounded || onPlatform);
        animator.SetBool("iswalking", isMoving);
        if (!isKnocked)
        {
            PhysicsMovement(moveDirecton);
        }
    }

    void PhysicsMovement(Vector2 direction)
    {
        Vector3 dir = (transform.forward * direction.y) + (transform.right * direction.x);
        Vector3 targetVelocity = dir.normalized * movSpeed;

        rb.linearVelocity = new Vector3(targetVelocity.x, rb.linearVelocity.y, targetVelocity.z);
    }

    void Jump()
    {
        animator.SetTrigger("jump");
        if (transform.parent != null)
        {
        transform.SetParent(null);
        }
        if (rb.linearVelocity.y < 0) 
        {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
        }
        rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
    }

    void Dash()
    {
     animator.SetBool("isrunning", true);
        movSpeed = 9.0f; 
        freeLookCam.Lens.FieldOfView = 80.0f;
    }

    void ResetSpeed()
    {
        animator.SetBool("isrunning", false);


        movSpeed = 4.0f;
        freeLookCam.Lens.FieldOfView = 70.0f;
    }

    private void OnDrawGizmos()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(groundCheck.position, Vector3.down * groundDistance);
        }
    }

     public void ApplyKnockback(Vector3 enemyPosition)
{
    isKnocked = true;

    knockbackTimer = knockbackDuration;

    Vector3 direction =
        (transform.position - enemyPosition).normalized;

    direction.y = 0;

    rb.linearVelocity = Vector3.zero;

    rb.AddForce(direction * knockbackForce, ForceMode.Impulse);
}
}
   
}
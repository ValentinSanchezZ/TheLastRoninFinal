
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Configuracion de Datos")]
    [SerializeField] private float MovSpeed = 4.0f;
    [SerializeField] private float JumpForce = 10.0f;
     [SerializeField] private Rigidbody Rb;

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
     [SerializeField] private Transform CamaraMovement;
    Vector2 moveDirecton;
        void Start()
    {

         jumpAction.action.Enable();
         Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false; 
    }

    // Update is called once per frame
    void Update()
    { 
        //Raycast cosas
        isGrounded = Physics.Raycast(groundCheck.position, Vector3.down, groundDistance, groundMask);
        moveDirecton = moveAction.action.ReadValue<Vector2>();

        onPlatform = Physics.Raycast(platformCheck.position, Vector3.down, out hit, groundDistance, platformMask);

        if (onPlatform)
        {
            transform.SetParent(hit.collider.transform, true);
        }
        else
        {
             transform.SetParent(null);
        }

        //camara
        float targetAngle = CamaraMovement.eulerAngles.y;
        Quaternion targetRotation = Quaternion.Euler(0, targetAngle, 0);

        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, 10f * Time.deltaTime);

        //Movimiento
       

        if (moveDirecton == Vector2.zero && (isGrounded || onPlatform))
    {
        Rb.linearVelocity = new Vector3(0, Rb.linearVelocity.y, 0);
    }
       
        //dash
        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
        {
            Dash();
        }
        else
        {
            ResetSpeed();
        }
        //Jump
        if (jumpAction.action.WasPerformedThisFrame() && (isGrounded|| onPlatform))
        {
            Jump();
        }
    }

    private void OnDrawGizmos()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(groundCheck.position, Vector3.down * groundDistance);
        }
    }

    private void FixedUpdate()
    {
        PhysicsMovement(moveDirecton);
    }


        void PhysicsMovement(Vector2 direction)
    {
        Vector3 dir = (transform.forward * direction.y) + (transform.right * direction.x);
        Vector3 targetVelocity = dir.normalized * MovSpeed;
        Rb.linearVelocity = new Vector3(targetVelocity.x, Rb.linearVelocity.y, targetVelocity.z);
    }

    void Jump()
    {
        transform.SetParent(null);
        Rb.AddForce(Vector3.up * JumpForce, ForceMode.VelocityChange);
    }

     
    void Dash()
    {
        MovSpeed = 7.0f; 
        freeLookCam.Lens.FieldOfView = 80.0f;
        }
    void ResetSpeed()
    {
        MovSpeed = 4.0f;
        freeLookCam.Lens.FieldOfView = 70.0f;
    }

    

    }

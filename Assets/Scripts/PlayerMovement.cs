
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    [SerializeField] private float MovSpeed = 4.0f;
    [SerializeField] private float JumpForce = 10.0f;

    [SerializeField] private Transform groundCheck; 
    [SerializeField] private float groundDistance = 0.4f; 
    [SerializeField] private LayerMask groundMask;
    private bool isGrounded;

    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private CinemachineCamera freeLookCam;

     [SerializeField] private InputActionReference jumpAction;
      [SerializeField] private Rigidbody Rb;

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

        isGrounded = Physics.Raycast(groundCheck.position, Vector3.down, groundDistance, groundMask);
        moveDirecton = moveAction.action.ReadValue<Vector2>();

        //camara
        float targetAngle = CamaraMovement.eulerAngles.y;
        Quaternion targetRotation = Quaternion.Euler(0, targetAngle, 0);

        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, 10f * Time.deltaTime);

        //Movimiento
        Vector3 inputDir = new Vector3( moveDirecton.x, 0, moveDirecton.y);
        Vector3 dir = Quaternion.Euler(0, targetAngle, 0) * inputDir;

        if (moveDirecton == Vector2.zero && isGrounded)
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
        if (jumpAction.action.WasPerformedThisFrame() && isGrounded)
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

        Rb.MovePosition(transform.position + dir.normalized * MovSpeed * Time.fixedDeltaTime);
    }

    void Jump()
    {
        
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

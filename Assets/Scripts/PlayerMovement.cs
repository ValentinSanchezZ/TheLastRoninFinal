using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Configuracion de Datos")]
    [SerializeField] private float MovSpeed = 4.0f;
    [SerializeField] private float JumpForce = 10.0f;
    [SerializeField] private Rigidbody Rb;

    [Header("Sistema de Vida")]
    [SerializeField] private int vida = 100;
    [SerializeField] private float tiempoEntreDano = 1.0f; // Daño cada 1 segundo
private float proximoDano; // Controla el reloj interno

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
    private bool puedeMoverse = true;
    private Vector3 posicionCongelada;

    [Header("Debug de Estado")]
    [SerializeField] private bool estadoActualDelOjo = true;

    void Start()
    {
        jumpAction.action.Enable();
        moveAction.action.Enable();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false; 
    }

    // --- DETECCIÓN DE DAÑO (PINCHOS) ---
    private void OnTriggerEnter(Collider other)
    {
        // 1. Verificamos el Tag
    // 2. Verificamos si ya pasó el tiempo suficiente para volver a recibir daño
    if (other.CompareTag("Pinchos") && Time.time >= proximoDano)
    {
        RecibirDano(10); // Quita 10 de vida
        proximoDano = Time.time + tiempoEntreDano; // Setea el reloj para el próximo segundo
    }
    }

    void RecibirDano(int cantidad)
    {
        vida -= cantidad;
        Debug.Log("<color=orange><b>[DAÑO]:</b> ¡Pinchos! Vida restante: " + vida + "</color>");

        if (vida <= 0)
        {
            Debug.Log("<color=red><b>[MUERTE]:</b> El jugador ha caído.</color>");
            Morir();
        }
    }

    void Morir()
    {
        // Aquí puedes reiniciar la escena o mover al jugador a un checkpoint
        transform.position = new Vector3(0, 5, 0); 
        vida = 100;
        Debug.Log("<color=cyan>Jugador reaparecido.</color>");
    }

    // --- FUNCIÓN PARA EL VISION MONSTER ---
    public void AlternarControl(bool estado)
    {
        puedeMoverse = estado;
        estadoActualDelOjo = estado;

        if (estado == false) 
        {
            posicionCongelada = transform.position;
            moveDirecton = Vector2.zero;
            Rb.linearVelocity = Vector3.zero;
            Rb.angularVelocity = Vector3.zero;
            Rb.isKinematic = true; 

            if (freeLookCam != null) freeLookCam.enabled = false;
            Debug.Log("<color=red><b>[ESTADO]: PARALIZADO POR EL OJO</b></color>");
            gameObject.name = "PLAYER [CONGELADO]";
        }
        else 
        {
            Rb.isKinematic = false;
            if (freeLookCam != null) freeLookCam.enabled = true;
            Debug.Log("<color=green><b>[ESTADO]: JUGADOR LIBRE</b></color>");
            gameObject.name = "Player";
        }
    }

    void Update()
    { 
        if (!puedeMoverse) return;

        if (groundCheck != null)
            isGrounded = Physics.Raycast(groundCheck.position, Vector3.down, groundDistance, groundMask);
        
        moveDirecton = moveAction.action.ReadValue<Vector2>();

        if (platformCheck != null)
            onPlatform = Physics.Raycast(platformCheck.position, Vector3.down, out hit, groundDistance, platformMask);

        if (onPlatform) transform.SetParent(hit.collider.transform, true);
        else transform.SetParent(null);

        float targetAngle = CamaraMovement.eulerAngles.y;
        Quaternion targetRotation = Quaternion.Euler(0, targetAngle, 0);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, 10f * Time.deltaTime);

        if (moveDirecton == Vector2.zero && (isGrounded || onPlatform))
        {
            Rb.linearVelocity = new Vector3(0, Rb.linearVelocity.y, 0);
        }
        
        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) Dash();
        else ResetSpeed();

        if (jumpAction.action.WasPerformedThisFrame() && (isGrounded || onPlatform)) Jump();
    }

    private void FixedUpdate()
    {
        if (puedeMoverse) PhysicsMovement(moveDirecton);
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
        if (freeLookCam != null) freeLookCam.Lens.FieldOfView = 80.0f;
    }

    void ResetSpeed()
    {
        MovSpeed = 4.0f;
        if (freeLookCam != null) freeLookCam.Lens.FieldOfView = 70.0f;
    }

    private void OnDrawGizmos()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(groundCheck.position, Vector3.down * groundDistance);
        }
    }
}
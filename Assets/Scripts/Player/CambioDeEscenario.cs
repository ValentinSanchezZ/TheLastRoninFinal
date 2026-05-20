using UnityEngine;

public class CambioDeEscenario : MonoBehaviour
{
    [SerializeField] private Animator Transicion;
    [SerializeField] private bool Espiritual = false; 
    [SerializeField] private GameObject objetosEspiritual;
    [SerializeField] private GameObject objetosTerrenal;

    [Header("Configuración de Iluminación")]
    [SerializeField] private Color colorTerrenal = Color.white;
    [SerializeField] private Color colorEspiritual = new Color(0.5f, 0f, 1f); // Morado galaxia
    [SerializeField] private Material skyboxTerrenal;
    [SerializeField] private Material skyboxEspiritual;
    [SerializeField] private PlayerController _playerController;

    void Start()
    {
        // Al inicio, el mundo espiritual está oculto pero "vivo"
        SetEstadoFisicoYVisual(objetosEspiritual, false);
        SetEstadoFisicoYVisual(objetosTerrenal, true);
    }

    void Update()
    {
        if (_playerController!=null&&      _playerController.puedeCambiarMundo && Input.GetKeyDown(KeyCode.E))
        {
            Transicion.SetTrigger("IniciarTransicion");
        }
    }

    public void CambioMundo()
    {
        Espiritual = !Espiritual;
        // Cambiar color de la luz ambiental
        RenderSettings.ambientLight = Espiritual ? colorEspiritual : colorTerrenal;
    
        // Cambiar del cielo
        RenderSettings.skybox = Espiritual ? skyboxEspiritual : skyboxTerrenal;
        SetEstadoFisicoYVisual(objetosEspiritual, Espiritual);
        SetEstadoFisicoYVisual(objetosTerrenal, !Espiritual);
    }

    private void SetEstadoFisicoYVisual(GameObject padre, bool estado)
    {
        //Enemigos
        Transform[] todosLosHijos = padre.GetComponentsInChildren<Transform>(true);
        foreach (Transform hijo in todosLosHijos)
        {
            if (hijo.CompareTag("Enemy"))
            {
                hijo.gameObject.SetActive(estado);
            }
        }
        
        // Apaga/Enciende los visuales
        MeshRenderer[] mallas = padre.GetComponentsInChildren<MeshRenderer>();
        foreach (MeshRenderer m in mallas)
        {
            if (m.CompareTag("Player")) continue;
            m.enabled = estado;
        }

        // Apaga/Enciende las colisiones
        Collider[] colisiones = padre.GetComponentsInChildren<Collider>();
        foreach (Collider c in colisiones)
        {
            if (c.CompareTag("Player")) continue;
            c.enabled = estado;
        }

        //PARTÍCULAS (Usando SetActive)
        ParticleSystem[] particulas = padre.GetComponentsInChildren<ParticleSystem>(true);
        foreach (ParticleSystem p in particulas)
        {
            p.gameObject.SetActive(estado);
            if (estado)
        {
            p.Play();
        }
        }
    }
}
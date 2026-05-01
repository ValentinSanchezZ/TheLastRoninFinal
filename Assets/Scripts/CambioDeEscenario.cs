using UnityEngine;

public class CambioDeEscenario : MonoBehaviour
{
    [SerializeField] private Animator Transicion;
    [SerializeField] private bool Espiritual = false; 
    [SerializeField] private GameObject objetosEspiritual;
    [SerializeField] private GameObject objetosTerrenal;

    void Start()
    {
        // Al inicio, el mundo espiritual está oculto pero "vivo"
        SetEstadoFisicoYVisual(objetosEspiritual, false);
        SetEstadoFisicoYVisual(objetosTerrenal, true);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Transicion.SetTrigger("IniciarTransicion");
        }
    }

    public void CambioMundo()
    {
        Espiritual = !Espiritual;
        SetEstadoFisicoYVisual(objetosEspiritual, Espiritual);
        SetEstadoFisicoYVisual(objetosTerrenal, !Espiritual);
    }

    private void SetEstadoFisicoYVisual(GameObject padre, bool estado)
    {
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
    }
}
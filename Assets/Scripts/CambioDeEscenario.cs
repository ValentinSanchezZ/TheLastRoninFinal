using UnityEngine;

public class CambioDeEscenario : MonoBehaviour
{
    [SerializeField] private Animator Transicion;
    [SerializeField] private bool Espiritual = false; 
    [SerializeField] private GameObject objetosEspiritual;
    [SerializeField] private GameObject objetosTerrenal;
    void Start()
    {
        objetosEspiritual.SetActive(false);
    }

    // Update is called once per frame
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
       objetosEspiritual.SetActive(Espiritual);
       objetosTerrenal.SetActive(!Espiritual);
    }

}

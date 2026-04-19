using UnityEngine;

public class CambioDeEscenario : MonoBehaviour
{
    [SerializeField] private Animator Transicion;
    [SerializeField] private bool Espiritual = false; 
    [SerializeField] private GameObject objetosEspiritual;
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
    }

}

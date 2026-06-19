using UnityEngine;

public class cambio_de_modelo : MonoBehaviour
{
    [Header("PERSONAJES")]
    public GameObject personaje1;
    public GameObject personaje2;

    private bool usandoPersonaje1 = true;

    void Start()
    {personaje2.transform.position = personaje1.transform.position;
        personaje1.SetActive(true);
        personaje2.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            CambiarModelo();
        }
    }

    void CambiarModelo()
    {
        usandoPersonaje1 = !usandoPersonaje1;

        personaje1.SetActive(usandoPersonaje1);
        personaje2.SetActive(!usandoPersonaje1);
        if (usandoPersonaje1)
        {
            personaje1.transform.position = personaje2.transform.position;
            personaje1.transform.rotation = personaje2.transform.rotation;

        }
        else { personaje2.transform.position = personaje1.transform.position;
            personaje2.transform.rotation = personaje1.transform.rotation;
        }
    }
}

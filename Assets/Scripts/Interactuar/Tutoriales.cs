using UnityEngine;
using TMPro;
using TheLastRonin.Player;
//Hecho por Valentin Sanchez

    public enum TipoDesbloqueo
    {
        Ninguno,
        Disparo,
        Salto,
        CambioMundo,
        Dash,
    }

namespace TheLastRonin.Tutoriales
{
    
public class Tutoriales : MonoBehaviour
{
    
    [SerializeField] private GameObject interactPanel;
    [SerializeField] private bool interactPanelBool;
    [SerializeField] private TMP_Text interactText;
    [SerializeField, TextArea(3, 3)] private string[] interactLines;
    [SerializeField] private bool visto = false;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private TipoDesbloqueo desbloqueo;

    // Update is called once per frame
    void Update()
    {
        if (interactPanelBool == true)
        {
            interactPanel.SetActive(true);
        }
        else
        {
            interactPanel.SetActive(false);
        }

            if (visto == true)
        {
            Destroy(gameObject);
        }
            
    }
    private void OnTriggerEnter(Collider collision)
{
    if (collision.gameObject.CompareTag("Player"))
    {
        interactPanelBool = true;

        if (interactLines.Length > 0)
        {
            interactText.text = interactLines[0];
        }

        switch (desbloqueo)
        {
            case TipoDesbloqueo.Disparo:
                playerController.desbloqueoDisparo = true;
                playerController.puedeDisparar = true;
                break;

            case TipoDesbloqueo.Salto:
                playerController.desbloqueoSalto = true;
                playerController.puedeSaltar = true;
                break;

            case TipoDesbloqueo.CambioMundo:
                playerController.desbloqueoCambioMundo = true;
                playerController.puedeCambiarMundo = true;
                break;

            case TipoDesbloqueo.Dash:
                playerController.desbloqueoDash = true;
                playerController.puedeDashear = true;
                break;
        }
    }
}

    private void OnTriggerExit(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            interactPanelBool = false;
            visto = true;
            
        }
    }
}
}

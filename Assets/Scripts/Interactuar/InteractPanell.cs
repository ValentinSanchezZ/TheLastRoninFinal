using UnityEngine;
using TMPro;
using TheLastRonin.Interaction;
//Hecho por Valentin Sanchez

namespace TheLastRonin.Dialogue
{
public class InteractPanell : MonoBehaviour
{
    
    [SerializeField] private GameObject interactPanel;
    [SerializeField] private bool interactPanelBool;
    [SerializeField] private TMP_Text interactText;
    [SerializeField, TextArea(3, 3)] private string[] interactLines;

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
            
            
    }
    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Interact"))
        {

            Interactuable scriptDelObjeto = collision.gameObject.GetComponent<Interactuable>();
            if (scriptDelObjeto != null)
            {
                interactText.text = scriptDelObjeto.GetTexto();
            }

            interactPanelBool = true;

            if (interactLines.Length > 0)
            {
                interactText.text = interactLines[0]; 
            }
            
        }

    }

    private void OnTriggerExit(Collider collision)
    {
        if (collision.gameObject.CompareTag("Interact"))
        {
            interactPanelBool = false;
            
        }
    }
}
}

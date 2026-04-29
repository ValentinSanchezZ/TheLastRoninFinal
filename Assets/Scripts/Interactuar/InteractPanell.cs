using UnityEngine;
using TMPro;

public class InteractPanell : MonoBehaviour
{
    
    [SerializeField] private GameObject interactPanel;
    [SerializeField] private bool interactPanelBool;
    [SerializeField] private TMP_Text interactText;
    [SerializeField, TextArea(3, 3)] private string[] interactLines;
    [SerializeField] bool IsPlayerRanger;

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
            IsPlayerRanger = true;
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
            IsPlayerRanger = false;
            interactPanelBool = false;
            
        }
    }
}

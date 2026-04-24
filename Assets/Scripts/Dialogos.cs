using System.Collections;
using TMPro;
using UnityEngine;

public class Dialogos : MonoBehaviour
{
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField, TextArea(5, 7)] private string[] dialogueLines;
    [SerializeField, TextArea(5, 7)] private string[] dialogueLinesExtra;
    [SerializeField] bool IsPlayerRanger;
    [SerializeField] bool dialogueStart;
    [SerializeField] bool primeraVezTerminada = false;
    [SerializeField] int LineIndex;
    [SerializeField] float typingTime = 0.05f;

    void Update()
    {
        // CAMBIO: El input ahora detecta ambas situaciones de forma fluida
        if (IsPlayerRanger && Input.GetKeyDown(KeyCode.F))
        {
            if (!primeraVezTerminada)
            {
                if (!dialogueStart)
                {
                    StartDialogue();
                }
                else if (dialogueText.text == dialogueLines[LineIndex])
                {
                    NextDialogueLine();
                }
            }
            else // Si ya terminó la primera vez, entra aquí siempre
            {
                if (!dialogueStart)
                {
                    StartDialogueExtra();
                }
                else if (dialogueText.text == dialogueLinesExtra[LineIndex])
                {
                    NextDialogueLineExtra();
                }
            }
        }
    }

    private void StartDialogue()
    {
        dialogueStart = true;
        dialoguePanel.SetActive(true);
        LineIndex = 0;
        StartCoroutine(ShowLine());
    }

    private void StartDialogueExtra()
    {
        dialogueStart = true;
        dialoguePanel.SetActive(true);
        LineIndex = 0;
        StartCoroutine(ShowLineExtras());
    }

    private void NextDialogueLine()
    {
        LineIndex++;
        if (LineIndex < dialogueLines.Length)
        {
            StartCoroutine(ShowLine());
        }
        else
        {
            dialogueStart = false;
            dialoguePanel.SetActive(false);
            primeraVezTerminada = true;
            LineIndex = 0;
        }
    }

    private IEnumerator ShowLine()
    {
        dialogueText.text = string.Empty;
        foreach (char ch in dialogueLines[LineIndex])
        {
            dialogueText.text += ch;
            yield return new WaitForSeconds(typingTime);
        }
    }

    private IEnumerator ShowLineExtras()
    {
        dialogueText.text = string.Empty;
        foreach (char ch in dialogueLinesExtra[LineIndex])
        {
            dialogueText.text += ch;
            yield return new WaitForSeconds(typingTime);
        }
    }

    private void NextDialogueLineExtra()
    {
        LineIndex++;
        if (LineIndex < dialogueLinesExtra.Length)
        {
            StartCoroutine(ShowLineExtras());
        }
        else
        {
            // CAMBIO: Ahora sí reseteamos y cerramos el panel para los extras
            dialogueStart = false;
            dialoguePanel.SetActive(false);
            LineIndex = 0; // Importante para que la próxima vez empiece desde la frase 0
        }
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            IsPlayerRanger = true;
        }
    }

    private void OnTriggerExit(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            IsPlayerRanger = false;
            // OPCIONAL: Cerrar el diálogo si el jugador se aleja caminando
            dialogueStart = false;
            dialoguePanel.SetActive(false);
            StopAllCoroutines(); 
        }
    }
}
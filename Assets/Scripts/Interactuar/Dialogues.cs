using System.Collections;
using TMPro;
using UnityEngine;
using TheLastRonin.Player;
//Hecho por Valentin Sanchez

namespace TheLastRonin.Dialogue
{
   
public class Dialogues : MonoBehaviour
{
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private PlayerController player;

    
    [SerializeField, TextArea(5, 7)] private string[] dialogueLines;
    [SerializeField, TextArea(5, 7)] private string[] dialogueLinesExtra;
    [SerializeField] private bool IsPlayerRanger;
    [SerializeField] public static bool IsDialogueActive;
    [SerializeField] private bool dialogueStart;
    [SerializeField] private bool primeraVezTerminada = false;
    [SerializeField] private int LineIndex;
    [SerializeField] private float typingTime = 0.05f;

    void Update()
    {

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
                else
                {
                    StopAllCoroutines();
                    dialogueText.text = dialogueLines[LineIndex];
                }
            }
            else 
            {
                if (!dialogueStart)
                {
                    StartDialogueExtra();
                }
                else if (dialogueText.text == dialogueLinesExtra[LineIndex])
                {
                    NextDialogueLineExtra();
                }
                else
                {
                    StopAllCoroutines();
                    dialogueText.text = dialogueLinesExtra[LineIndex];
                }
            }
        }
    }

    private void StartDialogue()
    {
        dialogueStart = true;
        IsDialogueActive = true;
        dialoguePanel.SetActive(true);
        LineIndex = 0;
        player.SetParalisisDialogo(true);
        StartCoroutine(ShowLine());
    }

    private void StartDialogueExtra()
    {
        dialogueStart = true;
        IsDialogueActive = true;
        dialoguePanel.SetActive(true);
        LineIndex = 0;
        StartCoroutine(ShowLineExtras());
        player.SetParalisisDialogo(true);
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
            IsDialogueActive = false;
            dialoguePanel.SetActive(false);
            primeraVezTerminada = true;
            LineIndex = 0;
            player.SetParalisisDialogo(false);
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
            dialogueStart = false;
            IsDialogueActive = false;
            dialoguePanel.SetActive(false);
            LineIndex = 0;
            player.SetParalisisDialogo(false);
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
            dialogueStart = false;
            dialoguePanel.SetActive(false);
            StopAllCoroutines();
            
        }
    }
}
}
using System.Collections;
using TMPro;
using UnityEngine;
using TheLastRonin.Player;
//Hecho por Valentin Sanchez

namespace TheLastRonin.Dialogue
{
    
public class AutomaticsDialogues : MonoBehaviour
{
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private PlayerController player;

    [SerializeField, TextArea(5, 7)] private string[] dialogueLines;

    [SerializeField] private float typingTime = 0.05f;

    [SerializeField] private int lineIndex;
    [SerializeField] private bool dialogueStart;
    [SerializeField] private bool isTyping;
    [SerializeField] private bool playerInside;

    private void Update()
    {
        if (playerInside && dialogueStart && Input.GetKeyDown(KeyCode.F))
        {
            // Si todavía se está escribiendo el texto
            if (isTyping)
            {
                StopAllCoroutines();

                dialogueText.text = dialogueLines[lineIndex];

                isTyping = false;
            }
            else
            {
                NextDialogueLine();
            }
        }
    }

    private void StartDialogue()
    {
        dialogueStart = true;

        dialoguePanel.SetActive(true);

        lineIndex = 0;

        player.SetParalisisDialogo(true);

        StartCoroutine(ShowLine());
    }

    private IEnumerator ShowLine()
    {
        isTyping = true;

        dialogueText.text = string.Empty;

        foreach (char ch in dialogueLines[lineIndex])
        {
            dialogueText.text += ch;

            yield return new WaitForSeconds(typingTime);
        }

        isTyping = false;
    }

    private void NextDialogueLine()
    {
        lineIndex++;

        if (lineIndex < dialogueLines.Length)
        {
            StartCoroutine(ShowLine());
        }
        else
        {
            EndDialogue();
        }
    }

    private void EndDialogue()
    {
        dialogueStart = false;

        dialoguePanel.SetActive(false);

        player.SetParalisisDialogo(false);

        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInside = true;

            if (!dialogueStart)
            {
                StartDialogue();
            }
        }
    }

    private void OnTriggerExit(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInside = false;

            StopAllCoroutines();

            dialogueStart = false;

            dialoguePanel.SetActive(false);

            player.SetParalisisDialogo(false);

            Destroy(gameObject);
        }
    }
}
}
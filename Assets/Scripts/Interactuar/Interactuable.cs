using TMPro;
using UnityEngine;
using TheLastRonin.Dialogue;
//Hecho por Valentin Sanchez

namespace TheLastRonin.Interaction
{
    public class Interactuable : MonoBehaviour
    {
        [Header("Texto")]
        [SerializeField, TextArea(3, 3)]
        private string textoDeInteraccion;

        [Header("UI")]
        [SerializeField] private GameObject cartelInteraccion;
        [SerializeField] private TMP_Text textoUI;

        [SerializeField] private bool playerDentro;

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player"))
                return;

            playerDentro = true;
            textoUI.text = textoDeInteraccion;

            if (!Dialogues.IsDialogueActive)
                cartelInteraccion.SetActive(true);
        }

        private void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Player"))
                return;

            playerDentro = false;
            cartelInteraccion.SetActive(false);
        }

        private void Update()
        {
            if (playerDentro)
            {
                cartelInteraccion.SetActive(!Dialogues.IsDialogueActive);
            }
        }

        public string GetTexto()
        {
            return textoDeInteraccion;
        }
    }
}
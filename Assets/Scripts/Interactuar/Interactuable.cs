using TMPro;
using UnityEngine;
using TheLastRonin.Dialogue;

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

        private bool playerDentro;

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player"))
                return;

            playerDentro = true;
            textoUI.text = textoDeInteraccion;

            if (!Dialogos.IsDialogueActive)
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
                cartelInteraccion.SetActive(!Dialogos.IsDialogueActive);
            }
        }

        public string GetTexto()
        {
            return textoDeInteraccion;
        }
    }
}
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheLastRonin.UI
{
    public class starbutom : MonoBehaviour
    {
        [SerializeField] private string sceneName;

        // Función que ya tenías para cambiar de escena
        public void OnClick()
        {
            // Nos aseguramos de que el tiempo corra normal al cambiar de pantalla
            Time.timeScale = 1f; 
            SceneManager.LoadScene(sceneName);
        }

        // NUEVA FUNCIÓN: Agrégala aquí abajo para el botón de Salir
        public void OnClickSalir()
        {
            Debug.Log("El jugador ha salido del juego.");
            Application.Quit();
        }
    }
}
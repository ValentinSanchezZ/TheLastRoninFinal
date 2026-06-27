using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuPorCodigo : MonoBehaviour
{
    [SerializeField] public static bool juegoPausado = false;
    [SerializeField] private bool mostrarOpciones = false;

    [SerializeField] private float volumen = 1f;
    [SerializeField] private float brillo = 0.5f; // 0.5f es el 50% (Estado neutral)

    [Header("Imágenes para los Botones (Inspector)")]
    [SerializeField] private Texture2D imagenBotonNormal;
    [SerializeField] private Texture2D imagenBotonHover;   
    [SerializeField] private Texture2D imagenBotonClick;   

    private Texture2D texturaFondoNegro;
    private Texture2D texturaFondoBlanco;

    private void Start()
    {
        // Cargamos los ajustes. Si es la primera vez, se fuerza a 0.5f (50% de brillo)
        volumen = PlayerPrefs.GetFloat("Volumen", 1f);
        brillo = PlayerPrefs.GetFloat("Brillo", 0.5f); 
        
        AudioListener.volume = volumen;

        texturaFondoNegro = new Texture2D(1, 1);
        texturaFondoNegro.SetPixel(0, 0, Color.black);
        texturaFondoNegro.Apply();

        texturaFondoBlanco = new Texture2D(1, 1);
        texturaFondoBlanco.SetPixel(0, 0, Color.white);
        texturaFondoBlanco.Apply();

        RegresarAlJuego();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (juegoPausado) RegresarAlJuego();
            else PausarJuego();
        }
    }

    public void RegresarAlJuego()
    {
        Time.timeScale = 1f;
        juegoPausado = false;
        mostrarOpciones = false;

         Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
    }

    private void PausarJuego()
    {
        Time.timeScale = 0f;
        juegoPausado = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void OnGUI()
    {
        // --- SISTEMA DE BRILLO ---
        if (brillo < 0.5f)
        {
            float opacidadOscura = (0.5f - brillo) * 2f; 
            GUI.color = new Color(0, 0, 0, opacidadOscura);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), texturaFondoNegro);
        }
        else if (brillo > 0.5f)
        {
            float opacidadClara = (brillo - 0.5f) * 2f;
            GUI.color = new Color(1, 1, 1, opacidadClara);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), texturaFondoBlanco);
        }

        GUI.color = Color.white;

        if (!juegoPausado) return;

        // Fondo oscuro translúcido de fondo
        GUI.Box(new Rect(0, 0, Screen.width, Screen.height), "");

        // Asignación de texturas desde el inspector
        if (imagenBotonNormal != null) GUI.skin.button.normal.background = imagenBotonNormal;
        if (imagenBotonHover != null)  GUI.skin.button.hover.background = imagenBotonHover;
        if (imagenBotonClick != null)  GUI.skin.button.active.background = imagenBotonClick; 
        
        // Fuentes del Menú
        GUI.skin.button.fontSize = 16;
        GUI.skin.button.normal.textColor = Color.white;
        GUI.skin.button.hover.textColor = Color.white;
        GUI.skin.button.active.textColor = Color.white;

        GUI.skin.box.fontSize = 20; // Título de la ventana más grande

        if (mostrarOpciones)
        {
            DibujarVentanaOpciones();
        }
        else
        {
            DibujarVentanaPausa();
        }
    }

    private void DibujarVentanaPausa()
    {
        // --- CUADRADO GENERAL MÁS GRANDE (Ancho: 380, Alto: 480) ---
        int anchoMenu = 380;
        int altoMenu = 480;
        int x = (Screen.width - anchoMenu) / 2;
        int y = (Screen.height - altoMenu) / 2;

        GUI.Box(new Rect(x, y, anchoMenu, altoMenu), "\nJUEGO PAUSADO"); // \n añade un salto de línea para despegar el título del filo

        // --- BOTONES GIGANTES (Ancho: 320, Alto: 65) ---
        if (GUI.Button(new Rect(x + 30, y + 80, 320, 65), "Regresar")) RegresarAlJuego();
        
        if (GUI.Button(new Rect(x + 30, y + 170, 320, 65), "Empezar de Nuevo"))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        if (GUI.Button(new Rect(x + 30, y + 260, 320, 65), "Opciones")) mostrarOpciones = true;

        if (GUI.Button(new Rect(x + 30, y + 370, 320, 65), "Salir al Menú"))
        {
            Time.timeScale = 1f;
            
            // CAMBIO AQUÍ: Carga la escena número 1 (tu menú de inicio)
            // Si prefieres usar el nombre de la escena, puedes cambiar el 1 por "NombreDeTuEscena"
            SceneManager.LoadScene(2); 
        }
    }

    private void DibujarVentanaOpciones()
    {
        // --- VENTANA DE OPCIONES AMPLIA ---
        int anchoMenu = 420;
        int altoMenu = 400;
        int x = (Screen.width - anchoMenu) / 2;
        int y = (Screen.height - altoMenu) / 2;

        GUI.Box(new Rect(x, y, anchoMenu, altoMenu), "\nOPCIONES");

        GUI.skin.label.fontSize = 16;

        // --- VOLUMEN ---
        GUI.Label(new Rect(x + 40, y + 80, 340, 25), "Volumen: " + Mathf.Round(volumen * 100) + "%");
        float nuevoVolumen = GUI.HorizontalSlider(new Rect(x + 40, y + 115, 340, 30), volumen, 0f, 1f);
        if (nuevoVolumen != volumen)
        {
            volumen = nuevoVolumen;
            AudioListener.volume = volumen;
            PlayerPrefs.SetFloat("Volumen", volumen);
        }

        // --- BRILLO ---
        GUI.Label(new Rect(x + 40, y + 180, 340, 25), "Brillo: " + Mathf.Round(brillo * 100) + "%");
        float nuevoBrillo = GUI.HorizontalSlider(new Rect(x + 40, y + 215, 340, 30), brillo, 0f, 1f);
        if (nuevoBrillo != brillo)
        {
            brillo = nuevoBrillo;
            PlayerPrefs.SetFloat("Brillo", brillo);
        }

        // --- BOTÓN VOLVER ---
        if (GUI.Button(new Rect(x + 70, y + 295, 280, 65), "Volver")) mostrarOpciones = false;
    }
}
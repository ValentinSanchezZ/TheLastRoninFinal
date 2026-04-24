using UnityEngine;

public class DetectorSuelo : MonoBehaviour
{
    [Header("Configuración")]
    public float distancia = 0.2f;     // Qué tan largo es el rayo
    public LayerMask capaSuelo;       // Selecciona la capa "floor"
    public Color colorRayo = Color.red; // Color que verás en el editor

    public bool estaEnSuelo;

    void Update()
    {
        // Lanzamos el rayo hacia abajo (Vector3.down)
        estaEnSuelo = Physics.Raycast(transform.position, Vector3.down, distancia, capaSuelo);
    }

    // Esto dibuja el rayo en la ventana de Escena para que lo puedas calibrar
    private void OnDrawGizmos()
    {
        Gizmos.color = colorRayo;
        // Dibuja una línea desde la posición del objeto hacia abajo
        Gizmos.DrawRay(transform.position, Vector3.down * distancia);
    }
}
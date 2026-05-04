using UnityEngine;
using System.Collections;

public class EnemigoOjosPro : MonoBehaviour
{
    private GameObject player; 
    private PlayerMovement playerMov; 
    private bool mirandoFijo = false;
    private Animator anim;

    [Header("Ajustes de Tiempo")]
    public float tiempoBusqueda = 2f;
    public float tiempoParalisis = 3f;
    public float velocidadGiro = 10f;

    public void Configurar(GameObject p, MonoBehaviour m)
    {
        player = p;
        // Buscamos el script de movimiento en el jugador
        if (player != null) playerMov = player.GetComponentInChildren<PlayerMovement>();
        
        anim = GetComponentInChildren<Animator>(); // El animator suele estar en el modelo hijo
        StartCoroutine(SecuenciaEnemigo());
    }

    void Update()
    {
        if (mirandoFijo && player != null)
        {
            // Rotación suave hacia el jugador
            Vector3 direccion = player.transform.position - transform.position;
            direccion.y = 0; 
            
            if (direccion != Vector3.zero)
            {
                Quaternion rotacionObjetivo = Quaternion.LookRotation(direccion);
                transform.rotation = Quaternion.Slerp(transform.rotation, rotacionObjetivo, Time.deltaTime * velocidadGiro);
            }
        }
    }

    IEnumerator SecuenciaEnemigo()
    {
        // 1. Espera inicial (El monstruo se prepara)
        yield return new WaitForSeconds(tiempoBusqueda);

        // 2. ACTIVAR PARÁLISIS
        Debug.Log("<color=red>¡EL MONSTRUO TE ESTÁ MIRANDO!</color>");
        mirandoFijo = true; 
        
        // Pausamos la animación del monstruo para que se quede con el ojo abierto
        if (anim != null) anim.speed = 0; 

        if (playerMov != null) 
        {
            playerMov.AlternarControl(false); // Llamamos a la función del Player
        }

        // 3. Duración del efecto
        yield return new WaitForSeconds(tiempoParalisis);

        // 4. LIBERAR JUGADOR
        Debug.Log("<color=green>Libre...</color>");
        mirandoFijo = false;
        
        if (anim != null) anim.speed = 1; // Reanuda la animación

        if (playerMov != null) 
        {
            playerMov.AlternarControl(true); // Devuelve el control
        }
        
        // 5. Finalizar (Desaparece después de un momento)
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }
}
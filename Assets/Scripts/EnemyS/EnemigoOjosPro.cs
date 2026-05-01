using UnityEngine;
using System.Collections;

public class EnemigoOjosPro : MonoBehaviour
{
    private GameObject player; 
    private MonoBehaviour manager;
    private bool mirandoFijo = false;
    private Animator anim;

    public void Configurar(GameObject p, MonoBehaviour m)
    {
        player = p;
        manager = m;
        anim = GetComponent<Animator>();
        StartCoroutine(SecuenciaEnemigo());
    }

    void Update()
    {
        // Si el enemigo está en la fase de "mirar fijo", rotará hacia el jugador
        if (mirandoFijo && player != null)
        {
            Vector3 posicionMirada = player.transform.position;
            posicionMirada.y = transform.position.y; // Evita que el enemigo se incline hacia arriba/abajo
            transform.LookAt(posicionMirada);
        }
    }

    IEnumerator SecuenciaEnemigo()
    {
        // 1. El enemigo aparece y hace su animación normal (2 segundos)
        Debug.Log("Enemigo buscando...");
        yield return new WaitForSeconds(2f);

        // 2. MOMENTO DEL CONGELAMIENTO
        Debug.Log("¡TE VIO! Mirada fija.");
        
        // Pausamos la animación para que se quede en esa pose
        if (anim != null) anim.speed = 0; 
        
        // Activamos la rotación forzada hacia el jugador (Update)
        mirandoFijo = true; 

        // Congelamos al jugador
        if (player != null) 
        {
            player.SendMessage("AlternarControl", false, SendMessageOptions.DontRequireReceiver);
        }

        // 3. Se queda mirando fijo por 3 segundos (sin moverse, solo rotando los ojos/cuerpo)
        yield return new WaitForSeconds(3f);

        // 4. El jugador se libera
        mirandoFijo = false;
        if (player != null) 
        {
            player.SendMessage("AlternarControl", true, SendMessageOptions.DontRequireReceiver);
        }
        
        Debug.Log("Jugador libre.");

        // 5. El enemigo desaparece
        Destroy(gameObject);
    }
}
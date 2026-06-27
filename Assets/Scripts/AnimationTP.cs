using UnityEngine;
//Hecho por Valentin Sanchez

namespace TheLastRonin.UI
{
    
public class AnimationTP : MonoBehaviour
{
   [SerializeField] private Transform destinoActual;
   [SerializeField] private Transform playerActual;

    public void ConfigurarTeleport(Transform player, Transform destino)
    {
        playerActual = player;
        destinoActual = destino;
    }

    // Animation Event
    public void Teletransportar()
    {
        if (playerActual == null || destinoActual == null) return;

        Rigidbody rb = playerActual.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.position = destinoActual.position;
        }
        else
        {
            playerActual.position = destinoActual.position;
        }
    }
}
}


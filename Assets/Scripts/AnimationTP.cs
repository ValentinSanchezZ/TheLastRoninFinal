using UnityEngine;

namespace TheLastRonin.UI
{
    
public class AnimationTP : MonoBehaviour
{
    private Transform playerActual;
    private Transform destinoActual;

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


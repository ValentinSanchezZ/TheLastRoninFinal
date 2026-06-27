using UnityEngine;
using TheLastRonin.UI;
//Hecho por Valentin Sanchez

namespace TheLastRonin.World
{
    

public class TeleportPlayer : MonoBehaviour
{
    [SerializeField] private Transform destino;
    [SerializeField] private Animator animatorPortal;
    [SerializeField] private AnimationTP animationTP;

    private void OnTriggerEnter(Collider other)
{
    if (other.CompareTag("Player"))
    {
        animatorPortal.SetTrigger("Portal");

        Transform playerRoot = other.transform.root;

        animationTP.ConfigurarTeleport(playerRoot, destino);
    }
}
}
}

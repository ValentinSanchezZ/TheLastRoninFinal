using UnityEngine;
using TMPro;
using TheLastRonin.Player;

public enum TipoBloqueo
{
    Ninguno,
    Disparo,
    Salto,
    CambioMundo,
    Dash,
}

namespace TheLastRonin.PlayerControl
{

public class BlockAction : MonoBehaviour
{
    [SerializeField] private PlayerController playerController;

    [SerializeField] private TipoBloqueo bloqueo;

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {

            switch (bloqueo)
            {
                case TipoBloqueo.Disparo:

                    playerController.desbloqueoDisparo = false;
                    playerController.puedeDisparar = false;

                    break;

                case TipoBloqueo.Salto:

                    playerController.desbloqueoSalto = false;
                    playerController.puedeSaltar = false;

                    break;

                case TipoBloqueo.CambioMundo:

                    playerController.desbloqueoCambioMundo = false;
                    playerController.puedeCambiarMundo = false;

                    break;

                case TipoBloqueo.Dash:

                    playerController.desbloqueoDash = false;
                    playerController.puedeDashear = false;

                    break;
            }
        }
    }

    private void OnTriggerExit(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            switch (bloqueo)
            {
                case TipoBloqueo.Disparo:

                    playerController.desbloqueoDisparo = true;
                    playerController.puedeDisparar = true;

                    break;

                case TipoBloqueo.Salto:

                    playerController.desbloqueoSalto = true;
                    playerController.puedeSaltar = true;

                    break;

                case TipoBloqueo.CambioMundo:

                    playerController.desbloqueoCambioMundo = true;
                    playerController.puedeCambiarMundo = true;

                    break;

                case TipoBloqueo.Dash:

                    playerController.desbloqueoDash = true;
                    playerController.puedeDashear = true;

                    break;
            }
        }
    }

}
}

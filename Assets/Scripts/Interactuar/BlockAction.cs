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
    [SerializeField] private PlayerController _playerController;

    [SerializeField] private TipoBloqueo bloqueo;

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {

            switch (bloqueo)
            {
                case TipoBloqueo.Disparo:

                    _playerController.desbloqueoDisparo = false;
                    _playerController.puedeDisparar = false;

                    break;

                case TipoBloqueo.Salto:

                    _playerController.desbloqueoSalto = false;
                    _playerController.puedeSaltar = false;

                    break;

                case TipoBloqueo.CambioMundo:

                    _playerController.desbloqueoCambioMundo = false;
                    _playerController.puedeCambiarMundo = false;

                    break;

                case TipoBloqueo.Dash:

                    _playerController.desbloqueoDash = false;
                    _playerController.puedeDashear = false;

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

                    _playerController.desbloqueoDisparo = true;
                    _playerController.puedeDisparar = true;

                    break;

                case TipoBloqueo.Salto:

                    _playerController.desbloqueoSalto = true;
                    _playerController.puedeSaltar = true;

                    break;

                case TipoBloqueo.CambioMundo:

                    _playerController.desbloqueoCambioMundo = true;
                    _playerController.puedeCambiarMundo = true;

                    break;

                case TipoBloqueo.Dash:

                    _playerController.desbloqueoDash = true;
                    _playerController.puedeDashear = true;

                    break;
            }
        }
    }

}
}

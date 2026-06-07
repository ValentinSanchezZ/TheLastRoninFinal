using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private bool puedeMoverse = true;
    [SerializeField] private bool puedeDisparar = true;
    [SerializeField] private bool puedeSaltar = true;
    [SerializeField] private bool puedeMoverCamara = true;
    [SerializeField] private bool puedeCambiarMundo = true;
    [SerializeField] private bool puedeDashear = true;

    //desbloqueos de habilidades tutorial
    [SerializeField] private bool desbloqueoDisparo;
    [SerializeField] private bool desbloqueoSalto;
    [SerializeField] private bool desbloqueoCambioMundo;
    [SerializeField] private bool desbloqueoDash;

    public void SetParalisisTotal(bool estado)
{
    if (estado)
    {
        // BLOQUEA TODO
        puedeMoverse = false;
        puedeDisparar = false;
        puedeSaltar = false;
        puedeMoverCamara = false;
        puedeCambiarMundo = false;
        puedeDashear = false;
    }
    else
    {
        // RESTAURA SOLO LO DESBLOQUEADO
        puedeMoverse = true;
        puedeMoverCamara = true;

        puedeDisparar = desbloqueoDisparo;
        puedeSaltar = desbloqueoSalto;
        puedeCambiarMundo = desbloqueoCambioMundo;
        puedeDashear = desbloqueoDash;
    }
}
     public void SetParalisisDialogo(bool estado)
    {
        if (estado)
        {
        // Bloquea TODO temporalmente
        puedeMoverse = false;
        puedeDisparar = false;
        puedeSaltar = false;
        puedeMoverCamara = false;
        puedeCambiarMundo = false;
        }
        else
        {
        // Vuelve solo lo desbloqueado
        puedeMoverse = true;
        puedeMoverCamara = true;

        puedeDisparar = desbloqueoDisparo;
        puedeSaltar = desbloqueoSalto;
        puedeCambiarMundo = desbloqueoCambioMundo;
        puedeDashear = desbloqueoDash;
        }
    }

}

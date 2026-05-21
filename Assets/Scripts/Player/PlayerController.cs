using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public bool puedeMoverse = true;
    public bool puedeDisparar = true;
    public bool puedeSaltar = true;
    public bool puedeMoverCamara = true;
    public bool puedeCambiarMundo = true;
    public bool puedeDashear = true;

    //desbloqueos de habilidades tutorial
    public bool desbloqueoDisparo;
    public bool desbloqueoSalto;
    public bool desbloqueoCambioMundo;
    public bool desbloqueoDash;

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

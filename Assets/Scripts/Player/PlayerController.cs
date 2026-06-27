using UnityEngine;
//Hecho por Valentin Sanchez

namespace TheLastRonin.Player
{
 
public class PlayerController : MonoBehaviour
{
    [SerializeField] public bool puedeMoverse = true;
    [SerializeField] public bool puedeDisparar = true;
    [SerializeField] public bool puedeSaltar = true;
    [SerializeField] public bool puedeMoverCamara = true;
    [SerializeField] public bool puedeCambiarMundo = true;
    [SerializeField] public bool puedeDashear = true;

    //desbloqueos de habilidades tutorial
    [SerializeField] public bool desbloqueoDisparo;
    [SerializeField] public bool desbloqueoSalto;
    [SerializeField] public bool desbloqueoCambioMundo;
    [SerializeField] public bool desbloqueoDash;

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
   
}

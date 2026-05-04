using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public bool puedeMoverse = true;
    public bool puedeDisparar = true;
    public bool puedeSaltar = true;
    public bool puedeMoverCamara = true;

    public void SetParalisisTotal(bool estado)
    {
        puedeMoverse = !estado;
        puedeDisparar = !estado;
        puedeSaltar = !estado;
        puedeMoverCamara = !estado;
        
    }
}

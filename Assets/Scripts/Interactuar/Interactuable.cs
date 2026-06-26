using UnityEngine;

namespace TheLastRonin.Interaction
{
public class Interactuable : MonoBehaviour
{
   

    [SerializeField, TextArea(3, 3)] private string textoDeInteraccion;

    public string GetTexto()
    {
        return textoDeInteraccion;
    }
}
  
}


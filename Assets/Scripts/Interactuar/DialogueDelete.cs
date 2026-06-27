using UnityEngine;
//Hecho por Valentin Sanchez

namespace TheLastRonin.Dialogue
{
    
public class DialogueDelete : MonoBehaviour
{
    [SerializeField] private GameObject dialogoNuevo;
    [SerializeField] private GameObject dialogoViejo;

    // Update is called once per frame
    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(dialogoViejo);
            dialogoNuevo.SetActive(true);
        }
}

}
}

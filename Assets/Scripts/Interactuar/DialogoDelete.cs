using UnityEngine;

namespace TheLastRonin.Dialogue
{
    
public class DialogoDelete : MonoBehaviour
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

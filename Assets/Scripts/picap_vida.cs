using GLTFast.Schema;
using UnityEngine;

public class picap_vida : MonoBehaviour
{
    [SerializeField] private int healAmount = 1;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.SendMessage("Heal", healAmount, SendMessageOptions.DontRequireReceiver);


            Destroy(gameObject);
        }
    }
}

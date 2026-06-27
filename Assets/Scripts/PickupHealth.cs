using GLTFast.Schema;
using UnityEngine;

namespace TheLastRonin.Gameplay
{
public class PickupHealth : MonoBehaviour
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
}

using UnityEngine;

namespace TheLastRonin.Enemies.Types
{
public class EyesDeath : MonoBehaviour
{
    [SerializeField] bool IsPlayerRanger;
    void Update()
    {
        if (IsPlayerRanger && Input.GetKeyDown(KeyCode.F))
        {
            Destroy(gameObject);
        }
    }
    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            IsPlayerRanger = true;
        }

    }

    private void OnTriggerExit(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            IsPlayerRanger = false;
        }
    }
}
}

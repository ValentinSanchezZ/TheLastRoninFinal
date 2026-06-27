using UnityEngine;
//Hecho por Valentin Sanchez

namespace TheLastRonin.Enemies.Types
{
public class EyesDeath : MonoBehaviour
{
    [SerializeField] bool isPlayerRanger;
    void Update()
    {
        if (isPlayerRanger && Input.GetKeyDown(KeyCode.F))
        {
            Destroy(gameObject);
        }
    }
    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isPlayerRanger = true;
        }

    }

    private void OnTriggerExit(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isPlayerRanger = false;
        }
    }
}
}

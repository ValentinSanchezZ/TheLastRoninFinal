using UnityEngine;

public class InteractTengu : MonoBehaviour
{
    [SerializeField] private GameObject enemy;
    [SerializeField] bool IsPlayerRanger;
        void Update()
    {
        if (IsPlayerRanger && Input.GetKeyDown(KeyCode.F))
        {
            enemy.SetActive(true);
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


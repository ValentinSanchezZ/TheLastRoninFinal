using UnityEngine;
using TMPro;

public class SummonEnemy : MonoBehaviour
{
    [SerializeField] bool IsPlayerRanger;
    [SerializeField] private GameObject Enemy;
    [SerializeField] private Transform puntoAparicion;
    
    
    void Update()
    {
        if (IsPlayerRanger && Input.GetKeyDown(KeyCode.F))
        {
            Instantiate(Enemy, puntoAparicion.position, puntoAparicion.rotation);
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

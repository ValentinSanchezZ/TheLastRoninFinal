using UnityEngine;
//Hecho por Valentin Sanchez

public class SummonEnemys : MonoBehaviour

{
    [SerializeField] private GameObject enemy;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && other is CapsuleCollider)
        {
            enemy.SetActive(true);
        }
    }
    private void OnTriggerExit(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            enemy.SetActive(false);
        }
}
}
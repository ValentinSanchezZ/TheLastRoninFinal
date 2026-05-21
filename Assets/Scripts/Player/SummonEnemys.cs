using UnityEngine;

public class SummonEnemys : MonoBehaviour

{
    [SerializeField] private GameObject Enemy;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && other is CapsuleCollider)
        {
            Enemy.SetActive(true);
        }
    }
    private void OnTriggerExit(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Enemy.SetActive(false);
        }
}
}
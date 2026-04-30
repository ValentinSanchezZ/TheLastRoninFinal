using System.Diagnostics;
using UnityEngine;

public class EnemysBullet : MonoBehaviour
{
    [SerializeField] private float speed = 15f;
    [SerializeField] private float damageEnemy = 2f;
    
    private Vector3 moveDirection;

    public void Setup(Vector3 direction)
    {
        this.moveDirection = direction;
        Destroy(gameObject, 3f);
    }

    void Update()
    {
        transform.position += moveDirection * speed * Time.deltaTime;
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.SendMessage("TakeDamagePlayer", damageEnemy, SendMessageOptions.DontRequireReceiver);
            Destroy(gameObject);
            UnityEngine.Debug.Log("Daño player");
        }   
   
        if (other.CompareTag("world"))
        {
            Destroy(gameObject);
        }
    }
}


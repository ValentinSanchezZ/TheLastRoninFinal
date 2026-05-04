using UnityEngine;

public class EnemyParalize : MonoBehaviour
{
    [SerializeField] private Animator Paralyze;
    [SerializeField] private PlayerController player;
    
    void Start()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
    
        if (playerObj != null) 
        {
            player = playerObj.GetComponent<PlayerController>();
        }
    }

    private void ParalizePlayer()
    {
        if (player != null)
        {
            player.SetParalisisTotal(true);
        }
    }
    private void UnparalizePlayer()
    {
        if (player != null)
        {
            player.SetParalisisTotal(false);
        }
    }
}

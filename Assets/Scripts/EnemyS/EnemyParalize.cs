using UnityEngine;
using System;
using TheLastRonin.Player;
//Hecho por Valentin Sanchez

namespace TheLastRonin.Enemies.Types
{
public class EnemyParalize : MonoBehaviour
{
    [SerializeField] private Animator paralyze;
    [SerializeField] private PlayerController player;

    // EVENTO
    public static event Action<bool> OnPlayerParalyzed;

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

            // EVENTO
            OnPlayerParalyzed?.Invoke(true);
        }
    }

    private void UnparalizePlayer()
    {
        if (player != null)
        {
            player.SetParalisisTotal(false);

            // EVENTO
            OnPlayerParalyzed?.Invoke(false);
        }
    }
}
}
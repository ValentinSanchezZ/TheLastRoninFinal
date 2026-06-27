using UnityEngine;
using System;
using TheLastRonin.UI;
using TheLastRonin.Player;
//Hecho por Valentin Sanchez

namespace TheLastRonin.World.Traps
{
public class TrapSpikes : MonoBehaviour
{
    [SerializeField] private float damageTrap = 10f;

    // EVENTO
    public static event Action OnTrapTriggered;

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerController>())
    {
        OnTrapTriggered?.Invoke();

        HealthBarTest health = other.GetComponentInParent<HealthBarTest>();

        if (health != null)
        {
            health.TakeDamagePlayer(damageTrap, transform.position);
        }
    }
    }
}
}




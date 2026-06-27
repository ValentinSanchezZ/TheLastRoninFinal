using UnityEngine;
using TheLastRonin.UI;
using TheLastRonin.World;
using TheLastRonin.Enemies.Core;
using TheLastRonin.World.Traps;
using TheLastRonin.UI;
using TheLastRonin.Enemies.Types;
//Hecho por Valentin Sanchez

namespace TheLastRonin.Manager
{


public class GameManager : MonoBehaviour
{
    [SerializeField] private int enemigosMuertos;

    [SerializeField] private HealthBarTest playerHealth;

    private void OnEnable()
    {
        // PLAYER
        playerHealth.OnPlayerDeath += GameOver;
        playerHealth.OnPlayerDamaged += PlayerDamaged;

        // ENEMIGOS
        EnemyBase.OnAnyEnemyDeath += EnemyKilled;

        // MUNDO
        WorldChanger.OnWorldChanged += WorldChanged;

        // TRAMPAS
        TrapSpikes.OnTrapTriggered += TrapActivated;

        // PARALISIS
        EnemyParalize.OnPlayerParalyzed += ParalizeState;
    }

    private void OnDisable()
    {
        playerHealth.OnPlayerDeath -= GameOver;
        playerHealth.OnPlayerDamaged -= PlayerDamaged;

        EnemyBase.OnAnyEnemyDeath -= EnemyKilled;

        WorldChanger.OnWorldChanged -= WorldChanged;

        TrapSpikes.OnTrapTriggered -= TrapActivated;

        EnemyParalize.OnPlayerParalyzed -= ParalizeState;
    }

    void GameOver()
    {
        Debug.Log("GAME OVER");
    }

    void PlayerDamaged(float vida)
    {
        Debug.Log("Vida restante: " + vida);
    }

    void EnemyKilled()
    {
        enemigosMuertos++;

        Debug.Log("Enemigos muertos: " + enemigosMuertos);
    }

    void WorldChanged(WorldType world)
    {
        Debug.Log("Cambio de mundo: " + world);
    }

    void TrapActivated()
    {
        Debug.Log("Trampa activada");
    }

    void ParalizeState(bool active)
    {
        Debug.Log("Parálisis: " + active);
    }
}
}

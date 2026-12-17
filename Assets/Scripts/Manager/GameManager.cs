using UnityEngine;
using TheLastRonin.UI;
using TheLastRonin.World;
using TheLastRonin.Enemies.Core;
using TheLastRonin.World.Traps;
using TheLastRonin.UI;
using TheLastRonin.Enemies.Types;
using System.Collections.Generic;
//Hecho por Valentin Sanchez

namespace TheLastRonin.Manager
{


public class GameManager : MonoBehaviour
{
    // Delegate propio para centralizar los mensajes de progreso de la partida.
    public delegate void GameMessageHandler(string message);

    // Struct ligero que se guarda por mundo en el diccionario de progreso.
    [System.Serializable]
    public struct WorldSessionStats
    {
        public int enemiesKilled;
        public int trapsTriggered;

        public WorldSessionStats(int enemiesKilled, int trapsTriggered)
        {
            this.enemiesKilled = enemiesKilled;
            this.trapsTriggered = trapsTriggered;
        }
    }

    [SerializeField] private int enemigosMuertos;

    [SerializeField] private HealthBarTest playerHealth;

    private readonly Dictionary<WorldType, WorldSessionStats> statsByWorld = new Dictionary<WorldType, WorldSessionStats>();
    private WorldType activeWorld = WorldType.Terrenal;
    private GameMessageHandler gameMessage;

    private void OnEnable()
    {
        gameMessage += LogGameMessage;
        statsByWorld[WorldType.Terrenal] = new WorldSessionStats(0, 0);
        statsByWorld[WorldType.Espiritual] = new WorldSessionStats(0, 0);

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
        gameMessage -= LogGameMessage;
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
        WorldSessionStats stats = statsByWorld[activeWorld];
        stats.enemiesKilled++;
        statsByWorld[activeWorld] = stats;
        gameMessage?.Invoke("Enemigos muertos: " + enemigosMuertos);
    }

    void WorldChanged(WorldType world)
    {
        activeWorld = world;
        gameMessage?.Invoke("Cambio de mundo: " + world);
    }

    void TrapActivated()
    {
        WorldSessionStats stats = statsByWorld[activeWorld];
        stats.trapsTriggered++;
        statsByWorld[activeWorld] = stats;
        gameMessage?.Invoke("Trampa activada");
    }

    void ParalizeState(bool active)
    {
        gameMessage?.Invoke("Parálisis: " + active);
    }

    private void LogGameMessage(string message)
    {
        Debug.Log(message);
    }
}
}

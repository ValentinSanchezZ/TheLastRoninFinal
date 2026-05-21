using UnityEngine;

public class GameManager : MonoBehaviour
{
    private int enemigosMuertos;

    [SerializeField] private HealthBarTest playerHealth;

    private void OnEnable()
    {
        // PLAYER
        playerHealth.OnPlayerDeath += GameOver;
        playerHealth.OnPlayerDamaged += PlayerDamaged;

        // ENEMIGOS
        TenguSmoll.OnEnemyDeath += EnemyKilled;
        EnemyMultiply.OnEnemyMultiplyDeath += EnemyKilled;
        EnemyShooter.OnEnemyShooterDeath += EnemyKilled;

        // MUNDO
        CambioDeEscenario.OnWorldChanged += WorldChanged;

        // TRAMPAS
        TrapSpikes.OnTrapTriggered += TrapActivated;

        // PARALISIS
        EnemyParalize.OnPlayerParalyzed += ParalizeState;
    }

    private void OnDisable()
    {
        playerHealth.OnPlayerDeath -= GameOver;
        playerHealth.OnPlayerDamaged -= PlayerDamaged;

        TenguSmoll.OnEnemyDeath -= EnemyKilled;
        EnemyMultiply.OnEnemyMultiplyDeath -= EnemyKilled;
        EnemyShooter.OnEnemyShooterDeath -= EnemyKilled;

        CambioDeEscenario.OnWorldChanged -= WorldChanged;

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

    void WorldChanged(bool espiritual)
    {
        Debug.Log("Cambio de mundo: " + espiritual);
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

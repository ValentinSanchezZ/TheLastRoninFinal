using UnityEngine;
//Hecho por Valentin Sanchez

namespace TheLastRonin.Enemies.Core
{
public class EnemyChecker : MonoBehaviour
{
    [Header("Objetos")]
    [SerializeField] private GameObject portal;
    [SerializeField] private GameObject barrera;

    [Header("Enemigos")]
    [SerializeField] private int enemigosRestantes;

    private bool peleaIniciada;

    private void Start()
    {
        portal.SetActive(true);
        barrera.SetActive(false);
    }

    private void OnEnable()
    {
        EnemyBase.OnAnyEnemyDeath += EnemyKilled;
    }

    private void OnDisable()
    {
        EnemyBase.OnAnyEnemyDeath -= EnemyKilled;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !peleaIniciada)
        {
            peleaIniciada = true;

            portal.SetActive(false);
            barrera.SetActive(true);
        }
    }

    private void EnemyKilled()
    {
        enemigosRestantes--;

        if (enemigosRestantes <= 0)
        {
            portal.SetActive(true);
            barrera.SetActive(false);
        }
    }
}
}

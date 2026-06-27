using UnityEngine;
using System.Collections.Generic;
//Hecho por Valentin Sanchez

namespace TheLastRonin.Enemies.Spawning
{
public class SummonEnemy : MonoBehaviour
{
    [Header("Enemy")]
    [SerializeField] private GameObject enemyPrefab;

    [Header("Spawn Points")]
    [SerializeField] private List<Transform> puntosAparicion = new List<Transform>();

    [Header("Opciones")]
    [SerializeField] private bool invocarSoloUnaVez = true;

    private bool yaInvocado;

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (invocarSoloUnaVez && yaInvocado)
                return;

            InvocarEnemigos();

            yaInvocado = true;
        }
    }

    private void InvocarEnemigos()
    {
        foreach (Transform punto in puntosAparicion)
        {
            if (punto != null)
            {
                Instantiate(enemyPrefab, punto.position, punto.rotation);
            }
        }
    }
}
}
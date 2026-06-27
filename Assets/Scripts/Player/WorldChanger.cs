using UnityEngine;
using System;
using TheLastRonin.Player;
//Hecho por Valentin Sanchez

namespace TheLastRonin.World
{
  
public class WorldChanger : MonoBehaviour
{
    [SerializeField] private Animator Transicion;
    [SerializeField] private WorldType currentWorld = WorldType.Terrenal;

    [SerializeField] private GameObject objetosEspiritual;
    [SerializeField] private GameObject objetosTerrenal;

    [Header("Configuración de Iluminación")]
    [SerializeField] private Color colorTerrenal = Color.white;
    [SerializeField] private Color colorEspiritual = new Color(0.5f, 0f, 1f);

    [SerializeField] private Material skyboxTerrenal;
    [SerializeField] private Material skyboxEspiritual;

    [SerializeField] private PlayerController playerController;

    // EVENTO
    public static event Action<WorldType> OnWorldChanged;

    void Start()
    {
        IniciarParticulas(objetosEspiritual);
    IniciarParticulas(objetosTerrenal);

    SetEstadoFisicoYVisual(objetosEspiritual, false);
    SetEstadoFisicoYVisual(objetosTerrenal, true);
    }

    void Update()
    {
        if (playerController != null &&
            playerController.puedeCambiarMundo &&
            Input.GetKeyDown(KeyCode.E))
        {
            Transicion.SetTrigger("IniciarTransicion");
        }
    }

    public void CambioMundo()
    {
            if (currentWorld == WorldType.Terrenal)
        {
            currentWorld = WorldType.Espiritual;
        }
        else
        {
             currentWorld = WorldType.Terrenal;
        }

        // EVENTO
        OnWorldChanged?.Invoke(currentWorld);

        bool espiritual = currentWorld == WorldType.Espiritual;

        RenderSettings.ambientLight =
            espiritual ? colorEspiritual : colorTerrenal;

        RenderSettings.skybox =
            espiritual ? skyboxEspiritual : skyboxTerrenal;

        SetEstadoFisicoYVisual(objetosEspiritual, espiritual);
        SetEstadoFisicoYVisual(objetosTerrenal, !espiritual);
    }

    private void SetEstadoFisicoYVisual(GameObject padre, bool estado)
    {

        MeshRenderer[] mallas =
            padre.GetComponentsInChildren<MeshRenderer>();

        foreach (MeshRenderer m in mallas)
        {
            if (m.CompareTag("Player")) continue;

            m.enabled = estado;
        }

        Collider[] colisiones =
            padre.GetComponentsInChildren<Collider>();

        foreach (Collider c in colisiones)
        {
            if (c.CompareTag("Player")) continue;

            c.enabled = estado;
        }

        ParticleSystem[] particulas =
    padre.GetComponentsInChildren<ParticleSystem>(true);

        foreach (ParticleSystem p in particulas)
        {
            ParticleSystemRenderer renderer =
                p.GetComponent<ParticleSystemRenderer>();

            if (renderer != null)
            {
                renderer.enabled = estado;
            }
        }

        Light[] luces =
        padre.GetComponentsInChildren<Light>(true);

        foreach (Light l in luces)
        {
            l.enabled = estado;
        }
    }
    private void IniciarParticulas(GameObject padre)
{
    ParticleSystem[] particulas =
        padre.GetComponentsInChildren<ParticleSystem>(true);

    foreach (ParticleSystem p in particulas)
    {
        p.Play(true);
    }
}
}
}
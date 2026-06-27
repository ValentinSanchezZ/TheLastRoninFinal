using System.Security;
using UnityEngine;
using TheLastRonin.World;
//Hecho por Valentin Sanchez

namespace TheLastRonin.Manager
{
 
public class ParticleWorldEffect : MonoBehaviour
{
    [SerializeField] private WorldType particleWorld;
    
    [Header("Referencias")]
    [SerializeField] private ParticleSystem particles;
    [SerializeField] private Light particleLight;

    [Header("Colores de particulas")]
    [SerializeField] private Color espiritualColor = Color.white;
    [SerializeField] private Color terrenalColor = Color.magenta;

    [Header("Colores de luz")]
    [SerializeField] private Color espiritualLightColor = Color.white;
    [SerializeField] private Color terrenalLightColor = Color.magenta;
    private void OnEnable()
    {
       WorldChanger.OnWorldChanged += ChangeParticle; 
    }

    private void OnDisable()
    {
       WorldChanger.OnWorldChanged -= ChangeParticle; 
    }

    void ChangeParticle(WorldType currentWorld)
    {
        bool sameWorld = currentWorld == particleWorld;

        ChangeParticleColor(sameWorld);
        ChangeLightColor(sameWorld);

        particles.Clear();
        particles.Play();
    }

    void ChangeParticleColor(bool sameWorld)
    {
        if (particles == null) return;
        Color targetColor = sameWorld ? espiritualColor : terrenalColor;

        var main = particles.main;
        main.startColor = targetColor;

        ParticleSystem.Particle[] aliveParticles = new ParticleSystem.Particle[particles.main.maxParticles];
        int count = particles.GetParticles(aliveParticles);
        for (int i = 0; i < count; i++)
        {
            aliveParticles[i].startColor = targetColor;
        }
        particles.SetParticles(aliveParticles, count);
    }

    void ChangeLightColor(bool sameWorld)
    {
        if (particleLight == null) return;
        
        particleLight.color = sameWorld ? espiritualLightColor : terrenalLightColor;
    }
}
}

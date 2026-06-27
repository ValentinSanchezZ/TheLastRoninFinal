using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TheLastRonin.Audio;
//Hecho por Valentin Sanchez

namespace TheLastRonin.Manager
{
    

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [Header("Audio")]
    public AudioSource audioSource;

    [Header("Volume")]
    [Range(0f, 1f)]
    [SerializeField] private float musicVolume = 0.3f;

    [Header("Fade")]
   [SerializeField] private float fadeDuration = 1f;

    [Header("Default Music (Menu / sin zona)")]
    [SerializeField] private AudioClip defaultTerrenalMusic;
    [SerializeField] private AudioClip defaultSpiritualMusic;

    [SerializeField] private MusicZone currentZone;
    [SerializeField] private bool spiritualWorld;
    [SerializeField] private AudioClip currentClip;
    [SerializeField] private Coroutine fadeCoroutine;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateMusic();
    }

    public void EnterZone(MusicZone zone)
    {
        currentZone = zone;
        UpdateMusic();
    }
    
    public void SetSpiritualWorld(bool active)
    {
        spiritualWorld = active;
        UpdateMusic();
    }

    void UpdateMusic()
    {
        AudioClip targetClip = null;

        // 1. PRIORIDAD: ZONA
        if (currentZone != null)
        {
            targetClip = spiritualWorld
                ? currentZone.espiritualMusic
                : currentZone.terrenalMusic;
        }
        // 2. FALLBACK: ESCENA / MENÚ
        else
        {
            targetClip = spiritualWorld
                ? defaultSpiritualMusic
                : defaultTerrenalMusic;
        }

        if (targetClip == null || targetClip == currentClip)
            return;

        currentClip = targetClip;

        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(FadeRoutine(targetClip));
    }

    IEnumerator FadeRoutine(AudioClip newClip)
    {
        while (audioSource.volume > 0)
    {
        audioSource.volume -= Time.deltaTime / fadeDuration;
        yield return null;
    }

    audioSource.volume = 0f;

    audioSource.Stop();

    // CAMBIO DE CLIP
    audioSource.clip = newClip;
    audioSource.Play();

    // FADE IN
    while (audioSource.volume < musicVolume)
    {
        audioSource.volume += Time.deltaTime / fadeDuration;
        yield return null;
    }

    audioSource.volume = musicVolume;
    }
}
}
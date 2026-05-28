using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [Header("Audio")]
    public AudioSource audioSource;

    [Header("Fade")]
    public float fadeDuration = 1f;

    [Header("Default Music (Menu / sin zona)")]
    public AudioClip defaultTerrenalMusic;
    public AudioClip defaultSpiritualMusic;

    private MusicZone currentZone;
    private bool spiritualWorld;
    private AudioClip currentClip;
    private Coroutine fadeCoroutine;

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

    // =========================
    // ZONES
    // =========================
    public void EnterZone(MusicZone zone)
    {
        currentZone = zone;
        UpdateMusic();
    }

    // =========================
    // SPIRITUAL MODE
    // =========================
    public void SetSpiritualWorld(bool active)
    {
        spiritualWorld = active;
        UpdateMusic();
    }

    // =========================
    // CORE LOGIC
    // =========================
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
        float startVolume = audioSource.volume;

        // FADE OUT
        while (audioSource.volume > 0)
        {
            audioSource.volume -= startVolume * Time.deltaTime / fadeDuration;
            yield return null;
        }

        audioSource.Stop();

        // CAMBIO DE CLIP
        audioSource.clip = newClip;
        audioSource.Play();

        // FADE IN
        while (audioSource.volume < startVolume)
        {
            audioSource.volume += startVolume * Time.deltaTime / fadeDuration;
            yield return null;
        }

        audioSource.volume = startVolume;
    }
}
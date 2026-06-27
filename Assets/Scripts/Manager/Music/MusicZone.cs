using UnityEngine;
using TheLastRonin.Manager;
//Hecho por Valentin Sanchez

namespace TheLastRonin.Audio
{
public class MusicZone : MonoBehaviour
{
    public AudioClip terrenalMusic;
    public AudioClip espiritualMusic;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        MusicManager.Instance.EnterZone(this);
    }
}
}
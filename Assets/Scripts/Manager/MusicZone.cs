using UnityEngine;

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
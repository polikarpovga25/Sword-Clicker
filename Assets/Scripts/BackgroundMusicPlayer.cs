using UnityEngine;

public class BackgroundMusicPlayer : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip musicClip;
    public float volume = 0.5f;

    private void Start()
    {
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        if (musicClip != null)
        {
            audioSource.clip = musicClip;
            audioSource.volume = volume;
            audioSource.loop = true;
            audioSource.Play();
        }
    }
}
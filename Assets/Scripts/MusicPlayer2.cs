using UnityEngine;

public class MusicPlayer2 : MonoBehaviour
{
    public static MusicPlayer2 Instance;

    public AudioSource audioSource;

    void Awake()
    {
        Instance = this;
    }

    public void PlayMusic()
    {
        audioSource.Play();
    }

    public bool IsPlaying()
    {
        return audioSource.isPlaying;
    }

    public float SongTime()
    {
        return audioSource.time; // current timestamp
    }
}

using UnityEngine;

public class MusicPlayer : MonoBehaviour 
 {
   public AudioSource music;
   public bool isGameStarted = false;

   void Start()
    {
      music.Pause();
    }

   public void StartGame()
    {
      isGameStarted = true;
      Time.timeScale = 1f;
      music.Play();
    }
 } 
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public bool isGameStarted = false;

    [Header("Score")]
    public int score = 0;   // total score

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Pause game at start
        Application.targetFrameRate = 120;
        Time.timeScale = 0f;
    }

    public void StartGame()
    {
        isGameStarted = true;
        Time.timeScale = 1f;
    }

    public void AddScore(int amount)
    {
     amount = Mathf.RoundToInt(amount * ComboScoreSystem.Instance.multiplier);

     score += amount;

     ComboScoreSystem.Instance.UpdateUI();
    }

}

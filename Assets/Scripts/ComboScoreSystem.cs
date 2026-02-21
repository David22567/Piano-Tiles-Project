using UnityEngine;
using TMPro;

public class ComboScoreSystem : MonoBehaviour
{
    public static ComboScoreSystem Instance;

    [Header("Combo Settings")]
    public float comboResetTime = 1.5f;
    public int comboCount = 0;
    float comboTimer = 0f;

    [Header("Rank")]
    public string currentRank = "D";
    public float multiplier = 1f;

    [Header("TMP UI")]
    public TMP_Text scoreText;
    public TMP_Text comboText;
    public TMP_Text rankText;

    private void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (comboCount > 0)
        {
            comboTimer -= Time.deltaTime;
            if (comboTimer <= 0)
            {
                ResetCombo();
            }
        }
    }

    public void RegisterTileHit()
    {
        comboCount++;
        comboTimer = comboResetTime;

        UpdateRank();
        UpdateUI();
    }

     public void ResetCombo()
    {
        comboCount = 0;
        multiplier = 1f;
        currentRank = "D";
        UpdateUI();
    }

    public void UpdateRank()
    {
        if (comboCount < 5)      { currentRank = "D"; multiplier = 1f; }
        else if (comboCount < 10){ currentRank = "C"; multiplier = 1.2f; }
        else if (comboCount < 15){ currentRank = "B"; multiplier = 1.5f; }
        else if (comboCount < 25){ currentRank = "A"; multiplier = 2f; }
        else if (comboCount < 35){ currentRank = "S"; multiplier = 2.5f; }
        else if (comboCount < 50){ currentRank = "SS"; multiplier = 3f; }
        else                    { currentRank = "SSS"; multiplier = 4f; }
    }

    public void UpdateUI()
    {
        scoreText.text = "Score: " + GameManager.Instance.score;
        comboText.text = "Combo: " + comboCount;
        rankText.text  = currentRank;
    }
}

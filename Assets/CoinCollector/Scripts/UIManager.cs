using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public TMP_Text scoreText, timerText, finalScoreText;
    public GameObject gameOverPanel;
    public Button restartButton;

    void Awake()
    {
        gameOverPanel.SetActive(false);
        restartButton.onClick.AddListener(() => GameManager.Instance.Restart());
    }

    public void UpdateScore(int score) { scoreText.text = "Koin: " + score; }

    public void UpdateTimer(float time)
    {
        int t = Mathf.CeilToInt(time);
        timerText.text = $"Waktu: {t / 60:00}:{t % 60:00}";
        timerText.color = t <= 10 ? Color.red : Color.white;
    }

    public void ShowGameOver(int score)
    {
        gameOverPanel.SetActive(true);
        finalScoreText.text = "Total Koin: " + score;
    }
}

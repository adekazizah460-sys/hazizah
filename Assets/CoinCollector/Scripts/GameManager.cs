using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public float gameDuration = 120f;
    public UIManager uiManager;
    public AudioSource sfxSource;
    public AudioClip coinSound;

    public int Score { get; private set; }
    public float TimeLeft { get; private set; }
    public bool IsPlaying { get; private set; }

    void Awake() { Instance = this; }

    void Start()
    {
        Score = 0;
        TimeLeft = gameDuration;
        IsPlaying = true;
        uiManager.UpdateScore(Score);
        uiManager.UpdateTimer(TimeLeft);
    }

    void Update()
    {
        if (!IsPlaying)
        {
            if (Input.GetKeyDown(KeyCode.R)) Restart();
            return;
        }
        TimeLeft = Mathf.Max(0f, TimeLeft - Time.deltaTime);
        uiManager.UpdateTimer(TimeLeft);
        if (TimeLeft <= 0f)
        {
            IsPlaying = false;
            uiManager.ShowGameOver(Score);
        }
    }

    public void CollectCoin()
    {
        if (!IsPlaying) return;
        Score += 1;
        uiManager.UpdateScore(Score);
        if (sfxSource && coinSound) sfxSource.PlayOneShot(coinSound);
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

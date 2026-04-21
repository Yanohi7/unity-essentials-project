using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    public float timeRemaining = 90f;
    public TextMeshProUGUI timerText;
    public GameObject gameOverPanel;

    private bool isRunning = false;

    void Start()
    {
        Time.timeScale = 1f;
        timerText.color = Color.white;
        UpdateTimerUI();
        StartTimer();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (isRunning && timeRemaining > 0f)
        {
            timeRemaining -= Time.deltaTime;

            if (timeRemaining <= 10f)
            {
                timerText.color = Color.red;
            }

            if (timeRemaining <= 0f)
            {
                timeRemaining = 0f;
                isRunning = false;
                UpdateTimerUI();
                EndGame();
                return;
            }

            UpdateTimerUI();
        }
    }

    public void StartTimer()
    {
        isRunning = true;
    }

    public void StopTimer()
    {
        isRunning = false;
    }

    public void ResetTimer()
    {
        timeRemaining = 90f;
        isRunning = false;
        timerText.color = Color.white;
        Time.timeScale = 1f;
        UpdateTimerUI();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    void EndGame()
    {
        Time.timeScale = 0f;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }
}
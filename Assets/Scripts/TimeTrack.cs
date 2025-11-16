using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    public TextMeshProUGUI timerText;   // Drag UI text here
    public float elapsedTime = 0f;      // Time since start
    public bool isRunning = true;       // Can pause if needed

    void Update()
    {
        if (!isRunning) return;

        elapsedTime += Time.deltaTime;
        UpdateTimerUI();
    }

    void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(elapsedTime / 60F);
        int seconds = Mathf.FloorToInt(elapsedTime % 60F);
        int milliseconds = Mathf.FloorToInt((elapsedTime * 1000F) % 1000F);

        timerText.text = $"{minutes:00}:{seconds:00}:{milliseconds:000}";
    }

    // Call this when player wins
    public void StopTimer()
    {
        isRunning = false;
    }
}

using UnityEngine;
using TMPro;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine.Networking;

[Serializable]
public class ScoreEntry
{
    public float time;
    public int health;
    public int correct;
    public int totalScore;
}

public class HighScoreManager : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI leaderboardText;

    [Header("Local Leaderboard Settings")]
    public int maxEntries = 5;
    private const string HighScoreKey = "HighScores";

    [Header("Database / PHP")]
    
    public string addScoreUrl = "http://localhost/StatQuest/add_score.php";

    private void Start()
    {
   
        List<ScoreEntry> scores = LoadScores();

     
        if (GameStats.Instance != null)
        {
            ScoreEntry newEntry = new ScoreEntry();
            newEntry.time = GameStats.Instance.timeTaken;
            newEntry.health = GameStats.Instance.healthLeft;
            newEntry.correct = GameStats.Instance.correctAnswers;

         
            newEntry.totalScore =
                newEntry.health + newEntry.correct * 100 - Mathf.FloorToInt(newEntry.time);

            scores.Add(newEntry);

           
            StartCoroutine(SendScoreToDatabase(newEntry));
        }
        else
        {
            Debug.LogWarning("HighScoreManager: GameStats.Instance is null, no new score added.");
        }

       
        scores.Sort((a, b) => b.totalScore.CompareTo(a.totalScore));

       
        if (scores.Count > maxEntries)
            scores = scores.GetRange(0, maxEntries);

      
        SaveScores(scores);

    
        ShowLeaderboard(scores);
    }

    // -------------------------------------------------------
    // Local leaderboard (PlayerPrefs)
    // -------------------------------------------------------

    private List<ScoreEntry> LoadScores()
    {
        List<ScoreEntry> list = new List<ScoreEntry>();

        if (!PlayerPrefs.HasKey(HighScoreKey))
            return list;

        string json = PlayerPrefs.GetString(HighScoreKey);
        ScoreEntryWrapper wrapper = JsonUtility.FromJson<ScoreEntryWrapper>(json);
        if (wrapper != null && wrapper.entries != null)
            list = new List<ScoreEntry>(wrapper.entries);

        return list;
    }

    private void SaveScores(List<ScoreEntry> scores)
    {
        ScoreEntryWrapper wrapper = new ScoreEntryWrapper();
        wrapper.entries = scores.ToArray();

        string json = JsonUtility.ToJson(wrapper);
        PlayerPrefs.SetString(HighScoreKey, json);
        PlayerPrefs.Save();
    }

    private void ShowLeaderboard(List<ScoreEntry> scores)
    {
        if (leaderboardText == null) return;

        leaderboardText.richText = true;
        leaderboardText.alignment = TextAlignmentOptions.TopLeft;

        System.Text.StringBuilder sb = new System.Text.StringBuilder();

   
        sb.AppendLine(
            $"{"RANK".PadRight(6)}" +
            $"{"TIME".PadRight(10)}" +
            $"{"HEALTH".PadRight(10)}" +
            $"{"CORRECT".PadRight(10)}" +
            "SCORE"
        );

        for (int i = 0; i < scores.Count; i++)
        {
            var s = scores[i];
            int minutes = Mathf.FloorToInt(s.time / 60f);
            int seconds = Mathf.FloorToInt(s.time % 60f);

            string timeFormatted = $"{minutes:00}:{seconds:00}";

            sb.AppendLine(
                $"{(i + 1).ToString().PadRight(6)}" +
                $"{timeFormatted.PadRight(10)}" +
                $"{s.health.ToString().PadRight(10)}" +
                $"{s.correct.ToString().PadRight(10)}" +
                $"{s.totalScore}"
            );
        }

        leaderboardText.text = sb.ToString();
    }

    [Serializable]
    private class ScoreEntryWrapper
    {
        public ScoreEntry[] entries;
    }

    // -------------------------------------------------------
    // Database upload (PHP + MySQL)
    // -------------------------------------------------------

    private IEnumerator SendScoreToDatabase(ScoreEntry entry)
    {
        if (string.IsNullOrEmpty(addScoreUrl))
        {
            Debug.LogWarning("HighScoreManager: addScoreUrl is empty, not sending to DB.");
            yield break;
        }

        WWWForm form = new WWWForm();

        
        string timeAsString = entry.time.ToString(CultureInfo.InvariantCulture);

        form.AddField("time_taken", timeAsString);
        form.AddField("health_left", entry.health);
        form.AddField("correct_answers", entry.correct);
        form.AddField("total_score", entry.totalScore);

        using (UnityWebRequest www = UnityWebRequest.Post(addScoreUrl, form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("HighScoreManager: Error sending score to DB: " + www.error);
            }
            else
            {
                Debug.Log("HighScoreManager: DB response -> " + www.downloadHandler.text);
            }
        }
    }
}

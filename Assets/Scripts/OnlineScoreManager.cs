using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Globalization;

public class OnlineScoreManager : MonoBehaviour
{
    // URL to your PHP file (matches your folder name: StatQuest)
    [SerializeField] private string addScoreUrl = "http://localhost/StatQuest/add_score.php";

    public IEnumerator SendScore(float timeTaken, int healthLeft, int correctAnswers, int totalScore)
    {
        WWWForm form = new WWWForm();

   
        string timeAsString = timeTaken.ToString(CultureInfo.InvariantCulture);

        form.AddField("time_taken", timeAsString);
        form.AddField("health_left", healthLeft);
        form.AddField("correct_answers", correctAnswers);
        form.AddField("total_score", totalScore);

        using (UnityWebRequest www = UnityWebRequest.Post(addScoreUrl, form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error sending score: " + www.error);
            }
            else
            {
                Debug.Log("DB response: " + www.downloadHandler.text);
            }
        }
    }
}

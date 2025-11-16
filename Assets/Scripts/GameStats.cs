using UnityEngine;

public class GameStats : MonoBehaviour
{
    public static GameStats Instance { get; private set; }

    public float timeTaken;
    public int healthLeft;
    public int correctAnswers;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void ResetStats()
    {
        timeTaken = 0f;
        healthLeft = 0;
        correctAnswers = 0;
    }
}

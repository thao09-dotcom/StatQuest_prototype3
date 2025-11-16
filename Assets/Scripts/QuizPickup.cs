using UnityEngine;

public enum QuizRewardType
{
    SpeedOrb,
    JumpOrb
}

public class QuizPickup : MonoBehaviour
{
    public QuizRewardType rewardType;
    public float speedAmount = 1f;   // how much to increase speed if rewarded
    public float jumpAmount = 2f;    // how much to increase jump if rewarded

    private bool used = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (used) return;
        if (!other.CompareTag("Player")) return;

        used = true;

        GameObject playerObj = other.gameObject;
        PlayerMovement pm = playerObj.GetComponent<PlayerMovement>();
        if (pm == null)
        {
            Debug.LogWarning("PlayerMovement not found on Player.");
            return;
        }

        // Ask a quiz question
        QuizManager.Instance.AskRandomQuestion(correct =>
        {
            if (correct)
            {
                // ➕ track correct answers
                if (GameStats.Instance != null)
                    GameStats.Instance.correctAnswers++;

                if (rewardType == QuizRewardType.SpeedOrb)
                {
                    pm.IncreaseSpeed(speedAmount);
                    UIManager.Instance.ShowMessage("Correct! You gained a SPEED orb.");
                }
                else if (rewardType == QuizRewardType.JumpOrb)
                {
                    pm.IncreaseJump(jumpAmount);
                    UIManager.Instance.ShowMessage("Correct! You gained a JUMP orb.");
                }

                Destroy(gameObject);
            }
            else
            {
                UIManager.Instance.ShowMessage("Incorrect… no orb this time.");
                Destroy(gameObject); // or let them retry by not destroying
            }
        });
    }
}

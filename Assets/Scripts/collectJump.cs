using UnityEngine;

public class collectJump : MonoBehaviour
{
    public float jumpBoost = 1f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        var player = other.GetComponent<PlayerMovement>();
        if (player != null)
        {
            player.IncreaseJump(jumpBoost);
            Destroy(gameObject);
        }
    }
}

using UnityEngine;

public class collectible : MonoBehaviour
{
    public float speedBoost = 1f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        var player = other.GetComponent<PlayerMovement>();
        if (player != null)
        {
            player.IncreaseSpeed(speedBoost);
            Destroy(gameObject);
        }
    }
}

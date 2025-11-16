using UnityEngine;

public class FallRespawn : MonoBehaviour
{
    public Transform respawnPoint;   // where the player respawns
    public int fallDamage = 20;      // how much damage falling does

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerMovement player = other.GetComponent<PlayerMovement>();
        if (player == null) return;

        // Deal damage
        player.TakeDamage(fallDamage);

        // Check if player died
        if (player.health <= 0) return;

        // Respawn
        other.transform.position = respawnPoint.position;

        // Stop any falling momentum
        Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
}

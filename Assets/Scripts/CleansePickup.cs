using UnityEngine;

public class CleansePickup : MonoBehaviour
{
    public GameObject cleansePanel;     // Assign CleansePanel here
    public float speedRemoveAmount = 1f;
    public float jumpRemoveAmount = 2f;

    private PlayerMovement player;
    private bool isChoosing = false;    // are we currently in a choice?

    private void Start()
    {
        // Ensure panel is OFF when the level starts
        if (cleansePanel != null)
            cleansePanel.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (isChoosing) return; // don't reopen if already choosing

        player = other.GetComponent<PlayerMovement>();
        if (player == null) return;

        isChoosing = true;

        if (cleansePanel != null)
            cleansePanel.SetActive(true);

        Time.timeScale = 0f;  // pause gameplay while choosing
    }

    // Called by Speed button
    public void OnChooseSpeed()
    {
        if (player != null)
        {
            if (player.speedCount > 0)
            {
                player.DecreaseSpeed(speedRemoveAmount);
                UIManager.Instance.ShowMessage("Removed one SPEED orb.", 3f);
            }
            else
            {
                UIManager.Instance.ShowMessage("No SPEED orbs to remove.", 3f);
            }
        }

        ClosePanel(removeOrb: true); // consume orb
    }

    // Called by Jump button
    public void OnChooseJump()
    {
        if (player != null)
        {
            if (player.jumpCount > 0)
            {
                player.DecreaseJump(jumpRemoveAmount);
                UIManager.Instance.ShowMessage("Removed one JUMP orb.", 3f);
            }
            else
            {
                UIManager.Instance.ShowMessage("No JUMP orbs to remove.", 3f);
            }
        }

        ClosePanel(removeOrb: true); // consume orb
    }

    // Called by Cancel button
    public void OnCancel()
    {
        UIManager.Instance.ShowMessage("Cleanse canceled. Orb not used.", 3f);
        ClosePanel(removeOrb: false); // keep orb
    }

    private void ClosePanel(bool removeOrb)
    {
        if (cleansePanel != null)
            cleansePanel.SetActive(false);

        Time.timeScale = 1f;   // resume game
        isChoosing = false;    // allow reuse on next collision

        if (removeOrb)
            Destroy(gameObject);   // only destroy if cleanse was actually used
    }
}

using UnityEngine;

public class Instructions : MonoBehaviour
{
    
    public enemy enemyRef;

    private void Awake()
    {
        
        if (enemyRef == null)
        {
            enemyRef = GetComponentInParent<enemy>();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        string msg;

        if (enemyRef != null)
        {
            msg = enemyRef.instructionMessage;
        }
        else
        {
            msg = "Enemy details not found.";
        }

        UIManager.Instance.ShowMessage(msg);
        Destroy(gameObject);
    }
}

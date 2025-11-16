using UnityEngine;
using UnityEngine.SceneManagement;

public enum EnemyStatType
{
    MeanEnemy,   // fast, cares about speed collectibles
    MedianEnemy, // balanced, needs both
    ModeEnemy    // strong, cares about jump collectibles
}

public class enemy : MonoBehaviour
{
    [Header("Patrol Settings")]
    public float left = 0f;
    public float right = 5f;
    public float baseSpeed = 2f;   // base speed to modify per type
    private float speed;
    private int dir = 1;
    public string instructionMessage;
    private SpriteRenderer sr;

    [Header("Stats Enemy Type (auto-random)")]
    public EnemyStatType enemyType;

    [Header("Collectible Requirements")]
    public int requiredSpeed = 0;  // how many speed collectibles needed
    public int requiredJump = 0;   // how many jump collectibles needed

    [Header("Damage Settings")]
    public int meanDamage = 15;
    public int medianDamage = 20;
    public int modeDamage = 25;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        speed = baseSpeed;

        // Randomly pick enemy type
        enemyType = (EnemyStatType)Random.Range(0, 3);
        SetupByType();
    }

    void SetupByType()
    {
        switch (enemyType)
        {
            case EnemyStatType.MeanEnemy:
                speed = baseSpeed * 5f; // faster
                requiredSpeed = 2;
                requiredJump = 0;

                transform.localScale = new Vector3(.5f, .5f, .5f);

                if (sr != null)
                    sr.color = Color.yellow;

                instructionMessage =
                    "This is a MEAN enemy!\nThey are FAST.\nCollect 2 SPEED orbs to beat them.";
                break;

            case EnemyStatType.MedianEnemy:
                // Balanced enemy, needs both
                speed = baseSpeed * 1.0f; // normal
                requiredSpeed = 1;
                requiredJump = 1;

                transform.localScale = new Vector3(1f, 1f, 1f);

                if (sr != null)
                    sr.color = Color.cyan;

                instructionMessage =
                    "This is a MEDIAN enemy!\nThey are BALANCED.\nCollect 1 SPEED and 1 JUMP orb.";
                break;

            case EnemyStatType.ModeEnemy:
                speed = baseSpeed * 0.5f; // slower but "strong"
                requiredSpeed = 0;
                requiredJump = 2;

                transform.localScale = new Vector3(2f, 2f, 1f);

                if (sr != null)
                    sr.color = Color.red;

                instructionMessage =
                    "This is a MODE enemy!\nThey are BIG and STRONG.\nCollect 2 JUMP orbs to beat them.";
                break;
        }

        Debug.Log($"Enemy spawned as {enemyType} | Needs speed={requiredSpeed}, jump={requiredJump}");
    }

    void Update()
    {
        transform.position += Vector3.right * dir * speed * Time.deltaTime;

        if (transform.position.x >= right) dir = -1;
        if (transform.position.x <= left) dir = 1;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            Resolve(collision.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            Resolve(collision.gameObject);
    }

    void Resolve(GameObject playerObj)
    {
        var player = playerObj.GetComponent<PlayerMovement>();
        if (player == null) return;

        int s = player.speedCount;
        int j = player.jumpCount;

        // Check requirements based on this enemy's type
        bool playerWins = (s >= requiredSpeed && j >= requiredJump);
        bool playerLoses = !playerWins;

        if (playerWins)
        {
            Debug.Log($"[{enemyType}] Enemy destroyed by player (speed={s}, jump={j}). Needed speed={requiredSpeed}, jump={requiredJump}");

            var timer = FindObjectOfType<GameTimer>();
            if (timer != null)
            {
                timer.isRunning = false;

                if (GameStats.Instance != null)
                    GameStats.Instance.timeTaken = timer.elapsedTime;
            }

            if (GameStats.Instance != null)
            {
                GameStats.Instance.healthLeft = player.health; // from PlayerMovement
            }

            Destroy(gameObject);
            SceneManager.LoadScene("Win");
        }

        else if (playerLoses)
        {
            Debug.Log($"[{enemyType}] Player hit by enemy (speed={s}, jump={j}). Needed speed={requiredSpeed}, jump={requiredJump}");
            int damage = GetDamageAmount();

            player.TakeDamage(damage);
        }
    }

    int GetDamageAmount()
    {
        switch (enemyType)
        {
            case EnemyStatType.MeanEnemy: return meanDamage;
            case EnemyStatType.MedianEnemy: return medianDamage;
            case EnemyStatType.ModeEnemy: return modeDamage;
        }
        return 10; // fallback
    }
}

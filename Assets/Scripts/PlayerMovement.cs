using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 10f;
    public int health = 100;

    // Track collectible counts
    public int speedCount { get; private set; }
    public int jumpCount { get; private set; }

    private Rigidbody2D rb;
    private bool isGrounded = true;

    private Camera mainCam;
    private float screenHalfWidth;
    private float screenHalfHeight;

    [Header("Health UI")]
    public Image healthImage;

    [Header("Invincibility Settings")]
    public float invincibilityDuration = 2f; // seconds of i-frames
    public float blinkInterval = 0.1f;       // how fast to blink

    private bool isInvincible = false;
    private Coroutine invincibilityRoutine;
    private SpriteRenderer sr;

    public float baseSpeed;
    public float baseJumpForce;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCam = Camera.main;
        sr = GetComponent<SpriteRenderer>();

        screenHalfHeight = mainCam.orthographicSize;
        screenHalfWidth = screenHalfHeight * mainCam.aspect;

        baseSpeed = speed;
        baseJumpForce = jumpForce;

        UpdateHealthUI();
    }

    public void DecreaseSpeed(float amount)
    {
        if (speedCount <= 0) return;

        speedCount--;
        speed -= amount;
        if (speed < baseSpeed) speed = baseSpeed;

        Debug.Log($"Speed decreased. speedCount = {speedCount}");
    }

    public void DecreaseJump(float amount)
    {
        if (jumpCount <= 0) return;

        jumpCount--;
        jumpForce -= amount;
        if (jumpForce < baseJumpForce) jumpForce = baseJumpForce;

        Debug.Log($"Jump decreased. jumpCount = {jumpCount}");
    }


    private void Update()
    {
        // Horizontal movement
        float moveX = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveX * speed, rb.linearVelocity.y);

        // Jump (Spacebar)
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
        }

     
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.contacts.Length > 0)
        {
            isGrounded = true;
        }
    }

    // -------- Health & Damage --------

    public void TakeDamage(int amount)
    {
        // If currently invincible, ignore damage
        if (isInvincible) return;

        health -= amount;
        if (health < 0) health = 0;

        UpdateHealthUI();

        if (health <= 0)
        {
            Die();
        }
        else
        {
            StartInvincibility();
        }
    }

    public void Heal(int amount)
    {
        health += amount;
        if (health > 100) health = 100;
        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        if (healthImage != null)
        {
            healthImage.fillAmount = (float)health / 100f;
        }
    }

    private void Die()
    {
        Debug.Log("Player died from damage.");

        var timer = FindObjectOfType<GameTimer>();
        if (timer != null) timer.isRunning = false;

        SceneManager.LoadScene("End");
    }

    // -------- Invincibility / Blink --------

    private void StartInvincibility()
    {
        if (invincibilityRoutine != null)
            StopCoroutine(invincibilityRoutine);

        invincibilityRoutine = StartCoroutine(InvincibilityCoroutine());
    }

    private IEnumerator InvincibilityCoroutine()
    {
        isInvincible = true;
        float elapsed = 0f;

        while (elapsed < invincibilityDuration)
        {
            if (sr != null)
                sr.enabled = !sr.enabled; // toggle visibility

            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval;
        }

        // ensure visible at the end
        if (sr != null)
            sr.enabled = true;

        isInvincible = false;
        invincibilityRoutine = null;
    }

    // -------- Powerups --------

    public void IncreaseSpeed(float amount)
    {
        speed += amount;
        speedCount += 1;
        Debug.Log($"Speed increased. speedCount = {speedCount}");
    }

    public void IncreaseJump(float amount)
    {
        jumpForce += amount;
        jumpCount += 1;
        Debug.Log($"Jump increased. jumpCount = {jumpCount}");
    }

    public bool HasBothPowerups()
    {
        return speedCount > 0 && jumpCount > 0;
    }
}

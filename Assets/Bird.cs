using UnityEngine;

public class Bird : MonoBehaviour
{
    public float jumpForce = 5f;

    private Rigidbody2D rb;

    public static bool gameOver = false;

    public GameObject ulangiPanel;
    public GameObject gameOverPanel;

    void Start()
    {
        gameOver = false;
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (gameOver) return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.linearVelocity = Vector2.up * jumpForce;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Pipe") ||
            collision.gameObject.CompareTag("Ground"))
        {
            gameOver = true;

            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = 0;

            // ✅ INI YANG BENAR
            if (PlayerHealth.health - 1 > 0)
            {
                ulangiPanel.SetActive(true); // masih ada nyawa setelah dikurangi
            }
            else
            {
                PlayerHealth.health = 0;

                FindObjectOfType<PlayerHealth>().UpdateHearts(); // 🔥 update UI

                gameOverPanel.SetActive(true);
            }
        }
    }
}
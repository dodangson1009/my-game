using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public Rigidbody2D rb;
    public Animator animator;

    public float movement = 5f;
    public float speed = 5f;
    public float jumpHeight = 7f;

    public bool isGround = true;
    private bool facingRight = true;

    public Text appleText;
    public int currentApples = 0;

    public GameObject panel;

    // ⭐ THÊM SỐ MẠNG ⭐
    public int lives = 3;
    public Text livesText;

    // ⭐ LƯU VỊ TRÍ HỒI SINH ⭐
    private Vector3 respawnPoint;

    void Start()
    {
        // Lưu vị trí xuất phát
        respawnPoint = transform.position;

        // Cập nhật UI lần đầu
        UpdateLivesUI();
    }

    void Update()
    {
        appleText.text = currentApples.ToString();

        movement = Input.GetAxis("Horizontal");
        transform.position += new Vector3(movement * Time.deltaTime * speed, 0f, 0f);

        Flip();

        if (Input.GetKey(KeyCode.Space) && isGround)
        {
            Jump();
            animator.SetBool("Jump", true);
            isGround = false;
        }

        if (Mathf.Abs(movement) > .1f)
            animator.SetFloat("Run", 1f);
        else
            animator.SetFloat("Run", 0f);
    }

    void Jump()
    {
        Vector2 velocity = rb.velocity;
        velocity.y = jumpHeight;
        rb.velocity = velocity;
    }

    void Flip()
    {
        if (movement < 0f && facingRight)
        {
            transform.eulerAngles = new Vector3(0f, -180f, 0f);
            facingRight = false;
        }
        else if (movement > 0f && !facingRight)
        {
            transform.eulerAngles = new Vector3(0f, 0f, 0f);
            facingRight = true;
        }
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.collider.tag == "Ground")
        {
            isGround = true;
            animator.SetBool("Jump", false);
        }

        if (other.collider.tag == "Saw" || other.collider.tag == "Spike")
        {
            TakeDamage();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Apple"))
        {
            currentApples++;
            Destroy(other.gameObject);
        }

        if (other.tag == "Cup")
        {
            SceneManager.LoadScene(0);
        }

        // ⭐ Nếu chạm checkpoint → lưu vị trí mới
        if (other.CompareTag("Checkpoint"))
        {
            respawnPoint = other.transform.position;
            Debug.Log("Checkpoint saved at: " + respawnPoint);
        }
    }

    // ⭐ GIẢM MẠNG VÀ XỬ LÝ HỒI SINH ⭐
    void TakeDamage()
    {
        lives--;
        UpdateLivesUI();

        if (lives <= 0)
        {
            Die(); // Hết mạng → game over
        }
        else
        {
            Respawn(); // Còn mạng → hồi sinh
        }
    }

    // ⭐ HỒI SINH NHÂN VẬT ⭐
    void Respawn()
    {
        Debug.Log("Respawn!");

        // Reset vị trí
        transform.position = respawnPoint;

        // Reset scale nếu đang lật ngược lúc chết
        transform.localScale = new Vector3(1, 1, 1);

        // Bật lại component
        this.enabled = true;
        animator.enabled = true;
        GetComponent<Collider2D>().enabled = true;

        // Cho rơi xuống bình thường
        rb.velocity = Vector2.zero;
    }

    // ⭐ GAME OVER ⭐
    void Die()
    {
        Debug.Log("Player Died.");

        this.enabled = false;
        animator.enabled = false;
        GetComponent<Collider2D>().enabled = false;

        transform.localScale = new Vector3(transform.localScale.x, -transform.localScale.y, 1);

        rb.velocity = new Vector2(0, 12f);

        Invoke("ShowDeathPanel", 1f);

        Destroy(gameObject, 2f);
    }

    void ShowDeathPanel()
    {
        panel.SetActive(true);
    }

    // ⭐ CẬP NHẬT UI SỐ MẠNG ⭐
    void UpdateLivesUI()
    {
        livesText.text = "Lives: " + lives;
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class Player2D : MonoBehaviour
{
    public PlayerStats stats;           // карточка игрока (speed, jumpForce)
    public SimpleJoystick joystick;     // джойстик

    public SfxPlayer sfx;
    public Animator _animator;
    public TextMeshProUGUI statusText;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private bool onGround;
    private int coins;
    private int coinsTotal;
    private bool isWon = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (_animator == null) _animator = GetComponent<Animator>();
        if (sfx == null) sfx = GetComponent<SfxPlayer>();
    }

    void Start()
    {
        // На всякий случай убираем баннер при старте любого уровня (даже после перезапуска)
        if (AdsManager.Instance != null)
            AdsManager.Instance.DestroyBanner();

        coinsTotal = GameObject.FindGameObjectsWithTag("Coin").Length;
        UpdateUI("Монеты: 0 / " + coinsTotal);
    }

    void Update()
    {
        if (isWon) return;

        if (Input.GetKeyDown(KeyCode.Space) && onGround)
        {
            Jump();
        }
    }

    void FixedUpdate()
    {
        if (isWon) return;

        float x = Input.GetAxisRaw("Horizontal");
        if (joystick != null && joystick.Horizontal() != 0)
        {
            x = joystick.Horizontal();
        }

        rb.linearVelocity = new Vector2(x * stats.speed, rb.linearVelocity.y);

        if (x != 0)
        {
            _animator.SetBool("isRunning", true);

            if (x > 0) spriteRenderer.flipX = false;
            else if (x < 0) spriteRenderer.flipX = true;
        }
        else
        {
            _animator.SetBool("isRunning", false);
        }
    }

    public void Jump()
    {
        if (onGround && !isWon)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, stats.jumpForce);
            onGround = false;
            if (sfx != null) sfx.PlayJump();          // ЗВУК: прыжок
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isWon) return;

        if (other.CompareTag("Coin"))
        {
            Destroy(other.gameObject);
            coins++;
            UpdateUI("Монеты: " + coins + " / " + coinsTotal);
            if (sfx != null) sfx.PlayPickup();        // ЗВУК: подбор монеты
        }

        if (other.CompareTag("Exit"))
        {
            if (!LevelController.Current.requireAllApples || coins >= coinsTotal)
            {
                StartCoroutine(WinRoutine());
            }
            else
            {
                UpdateUI("Соберите все монеты! (" + coins + " / " + coinsTotal + ")");
            }
        }
    }

    IEnumerator WinRoutine()
    {
        isWon = true;
        rb.linearVelocity = Vector2.zero;
        UpdateUI("ВЫ ВЫИГРАЛИ! ");
        if (sfx != null) sfx.PlayWin();               // ЗВУК: победа
        if (JuiceFx.I != null) JuiceFx.I.LevelComplete(transform.position);

        SaveSystem.LevelCompleted(LevelController.Current.levelNumber, coins);

        yield return new WaitForSeconds(3f);

        // Межстраничная реклама только между уровнями (сработает, если прошло >= 3 минут)
        if (AdsManager.Instance != null)
            AdsManager.Instance.OnResultsClosed();

        SceneManager.LoadScene(LevelController.Current.nextScene);
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (isWon) return;

        if (other.gameObject.CompareTag("Ground"))
        {
            onGround = true;
        }
    }

    void UpdateUI(string message)
    {
        if (statusText != null)
        {
            statusText.text = message;
        }
    }
}
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] PlayerStats stats;        // сюда перетащим PlayerStats
    public TextMeshProUGUI hpText;
    public GameObject[] hearts;                // иконки сердец в HUD

    [Header("Death Panel & Rewarded Ad")]
    public GameObject deathPanel;
    public GameObject extraLifeButton;

    int currentHealth;                         // ТЕКУЩЕЕ здоровье хранится здесь, не в ассете
    SpriteRenderer spriteRenderer;
    bool isInvincible = false;
    bool isDead = false;

    void Start()
    {
        Time.timeScale = 1f;
        isDead = false;
        currentHealth = stats.maxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (deathPanel != null) deathPanel.SetActive(false);
        UpdateUI();
    }

    public void TakeDamage(int damage)
    {
        if (isInvincible || isDead) return;

        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;
        UpdateUI();

        if (JuiceFx.I != null) JuiceFx.I.PlayerHurt(transform.position);

        if (currentHealth <= 0)
            ShowDeathPanel();
        else
            StartCoroutine(InvincibilityRoutine());
    }

    void ShowDeathPanel()
    {
        isDead = true;

        if (deathPanel != null)
        {
            deathPanel.SetActive(true);

            // Кнопка "+1 жизнь (реклама)" видна ТОЛЬКО если реклама загрузилась
            if (extraLifeButton != null)
            {
                bool canShow = AdsManager.Instance != null && AdsManager.Instance.RewardReady;
                extraLifeButton.SetActive(canShow);
            }

            Time.timeScale = 0f;
        }
        else
        {
            // Фолбэк, если на уровне не назначена DeathPanel
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    // Привяжите к кнопке "+1 Life (Ad)"
    public void OnExtraLifeButtonClicked()
    {
        if (AdsManager.Instance == null) return;

        // Воскрешение сработает ТОЛЬКО после полного просмотра рекламы
        AdsManager.Instance.ShowRewarded(Revive);
    }

    void Revive()
    {
        Time.timeScale = 1f;
        isDead = false;
        currentHealth = 1;
        UpdateUI();

        if (deathPanel != null) deathPanel.SetActive(false);

        // Короткая неуязвимость после воскрешения
        StartCoroutine(InvincibilityRoutine());
    }

    // Привяжите к кнопке "Restart"
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    IEnumerator InvincibilityRoutine()
    {
        isInvincible = true;
        for (int i = 0; i < stats.blinkCount; i++)
        {
            spriteRenderer.color = new Color(1f, 1f, 1f, stats.blinkAlpha);
            yield return new WaitForSeconds(stats.blinkInterval);
            spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(stats.blinkInterval);
        }
        isInvincible = false;
    }

    void UpdateUI()
    {
        if (hpText != null)
            hpText.text = "HP: " + currentHealth;

        if (hearts != null)
            for (int i = 0; i < hearts.Length; i++)
                hearts[i].SetActive(i < currentHealth);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Boss"))
            TakeDamage(stats.contactDamage);
    }
}
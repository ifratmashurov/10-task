using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Health : MonoBehaviour
{
    public int hp = 3;
    public int maxHp = 5;

    [Header("UI")]
    public TextMeshProUGUI hpText;

    [Header("Death Panel & Rewarded Ad")]
    public GameObject deathPanel;
    public GameObject extraLifeButton;

    [Header("Audio")]
    public SfxPlayer sfx;

    [Header("Invincibility")]
    public int blinkCount = 10;
    public float blinkInterval = 0.2f;

    private bool isInvincible;
    private bool isDead;
    private SpriteRenderer[] allRenderers;

    void Awake()
    {
        allRenderers = GetComponentsInChildren<SpriteRenderer>();
        if (sfx == null) sfx = GetComponent<SfxPlayer>();
    }

    void Start()
    {
        Time.timeScale = 1f;
        if (deathPanel != null) deathPanel.SetActive(false);
        UpdateHealthUI();
    }

    public void TakeDamage(int damage)
    {
        if (isInvincible || isDead) return;

        hp -= damage;
        UpdateHealthUI();

        if (hp <= 0)
        {
            StartCoroutine(DeathRoutine());
        }
        else
        {
            if (sfx != null) sfx.PlayHit();
            StartCoroutine(InvincibilityRoutine());
        }
    }

    public void Heal(int amount)
    {
        hp = Mathf.Min(hp + amount, maxHp);
        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        if (hpText != null)
        {
            hpText.text = $"ЖИЗНИ: {hp}";
        }
    }

    private IEnumerator DeathRoutine()
    {
        isDead = true;
        if (hpText != null) hpText.text = "ИГРА ОКОНЧЕНА!";

        if (sfx != null) sfx.PlayDeath();
        yield return new WaitForSeconds(0.5f);
        if (sfx != null) sfx.PlayLose();
        yield return new WaitForSeconds(1.0f);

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

    private void Revive()
    {
        Time.timeScale = 1f;
        isDead = false;
        hp = 1;
        UpdateHealthUI();

        if (deathPanel != null) deathPanel.SetActive(false);

        // Короткая неуязвимость, чтобы игрок не умер мгновенно в том же месте
        StartCoroutine(InvincibilityRoutine());
    }

    // Привяжите к кнопке "Restart"
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private IEnumerator InvincibilityRoutine()
    {
        isInvincible = true;
        for (int i = 0; i < blinkCount; i++)
        {
            foreach (var sr in allRenderers)
                if (sr != null) sr.enabled = !sr.enabled;
            yield return new WaitForSeconds(blinkInterval);
        }
        foreach (var sr in allRenderers)
            if (sr != null) sr.enabled = true;

        isInvincible = false;
    }
}
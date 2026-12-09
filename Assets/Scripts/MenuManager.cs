using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public GameObject mainPanel;           // кнопки Play, Settings, Quit, Reset
    public GameObject levelSelectPanel;    // панель выбора уровня
    public GameObject settingsPanel;       // НОВОЕ: панель настроек
    public Button[] levelButtons;          // 3 кнопки по порядку: уровень 1, 2, 3
    public string[] sceneNames = { "Level1", "Level2", "Level3" };
    public GameObject confirmPanel;        // окно "Сбросить прогресс?"
    public VolumeSlider volumeSlider;      // ползунок громкости (обновляется после Reset)

    void Start()
    {
        if (levelSelectPanel != null) levelSelectPanel.SetActive(false);
        if (confirmPanel != null) confirmPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);

        Invoke(nameof(ShowMenuBanner), 1.5f);
    }

    void ShowMenuBanner()
    {
        if (AdsManager.Instance != null)
            AdsManager.Instance.ShowBanner();
    }

    public void OpenSettings()   // кнопка Settings
    {
        if (mainPanel != null) mainPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    public void CloseSettings()  // кнопка Back внутри Settings
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (mainPanel != null) mainPanel.SetActive(true);
    }

    public void PlayGame()
    {
        if (mainPanel != null) mainPanel.SetActive(false);
        levelSelectPanel.SetActive(true);
        RefreshLevelButtons();
    }

    public void CloseLevelSelect()
    {
        levelSelectPanel.SetActive(false);
        if (mainPanel != null) mainPanel.SetActive(true);
    }

    void RefreshLevelButtons()
    {
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int levelNumber = i + 1;
            string scene = sceneNames[i];
            Button b = levelButtons[i];

            b.interactable = SaveSystem.IsUnlocked(levelNumber);
            b.onClick.RemoveAllListeners();
            b.onClick.AddListener(() =>
            {
                if (AdsManager.Instance != null)
                    AdsManager.Instance.DestroyBanner();

                SceneManager.LoadScene(scene);
            });
        }
    }

    public void OpenResetConfirm() => confirmPanel.SetActive(true);

    public void ConfirmReset()
    {
        SaveSystem.ResetAll();
        if (MusicPlayer.Instance != null) MusicPlayer.Instance.ApplySavedVolume();

        var vs = volumeSlider != null ? volumeSlider : FindFirstObjectByType<VolumeSlider>();
        if (vs != null) vs.Refresh();

        confirmPanel.SetActive(false);
    }

    public void CancelReset() => confirmPanel.SetActive(false);

    public void QuitGame()
    {
        Debug.Log("Quit");
        Application.Quit();
    }

    public void LoadMainMenu() => SceneManager.LoadScene("Menu");
}
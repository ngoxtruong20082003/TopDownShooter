using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject winPanel;

    private const string BgmKey = "vol_bgm";
    private const string SfxKey = "vol_sfx";

    private bool isPaused = false;

    void Start()
    {
        if (pausePanel != null)
            pausePanel.SetActive(false);

        float bgm = PlayerPrefs.GetFloat(BgmKey, 1f);
        float sfx = PlayerPrefs.GetFloat(SfxKey, 1f);

        AudioManager.Instance?.SetBgmVolume(bgm);
        AudioManager.Instance?.SetSfxVolume(sfx);

        if (bgmSlider != null)
        {
            bgmSlider.SetValueWithoutNotify(bgm);
            bgmSlider.onValueChanged.AddListener(OnBgmChanged);
        }
        if (sfxSlider != null)
        {
            sfxSlider.SetValueWithoutNotify(sfx);
            sfxSlider.onValueChanged.AddListener(OnSfxChanged);
        }
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb != null && kb.escapeKey.wasPressedThisFrame)
        {
            if (IsGameEnded()) return;
            Toggle();
        }
    }

    private bool IsGameEnded()
    {
        if (gameOverPanel != null && gameOverPanel.activeSelf) return true;
        if (winPanel != null && winPanel.activeSelf) return true;
        return false;
    }

    public void Toggle()
    {
        isPaused = !isPaused;
        if (pausePanel != null)
            pausePanel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;
        Cursor.visible = isPaused;
    }

    public void Resume()
    {
        if (!isPaused) return;
        Toggle();
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        isPaused = false;
        if (GameManager.Instance != null)
            GameManager.Instance.GoToMainMenu();
    }

    private void OnBgmChanged(float v)
    {
        AudioManager.Instance?.SetBgmVolume(v);
        PlayerPrefs.SetFloat(BgmKey, v);
    }

    private void OnSfxChanged(float v)
    {
        AudioManager.Instance?.SetSfxVolume(v);
        PlayerPrefs.SetFloat(SfxKey, v);
    }
}

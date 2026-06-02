using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set;}
    
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject winPanel;

    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject); 
            return;
        }

        Instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        if(gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if(winPanel != null)
            winPanel.SetActive(false);
        
        Time.timeScale = 1;
    }

    public void OnPlayerDied()
    {
        if(gameOverPanel != null)
            gameOverPanel.SetActive(true);
        Time.timeScale = 0;
    }

    public void OnBossDied()
    {
        if(winPanel != null)
            winPanel.SetActive(true);
        Time.timeScale = 0;
    }

    public void Retry()
    {
        if(GameProgress.Instance != null)
            GameProgress.Instance.Reset();
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        if(GameProgress.Instance != null)
            GameProgress.Instance.Reset();
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    private IEnumerator LoadSceneAsync(string sceneName)
    {
        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        while(!op.isDone) yield return null;
    }
    public void QuitGame()
    {
        Application.Quit();
    }

    public void NextLevel()
    {
        var playerStats = FindObjectOfType<PlayerStats>();
        var controller = FindObjectOfType<PlayerController>();
        if(GameProgress.Instance != null)
        {

            if(playerStats != null && GameProgress.Instance != null)
                GameProgress.Instance.saveCoins = playerStats.Coins;

            if(controller != null)
            {
                var loadout = controller.Loadout;
                if(loadout != null)
                {
                    GameProgress.Instance.savedLoadout = new GunData[loadout.Length];
                    for(int i = 0; i < loadout.Length; i++)
                    {
                        GameProgress.Instance.savedLoadout[i] = loadout[i];
                    }
                }
                GameProgress.Instance.savedGunIndex = controller.CurrentGunIndex;
            }

            GameProgress.Instance.NextFloor();
        }
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

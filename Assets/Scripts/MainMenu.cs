using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameplaySceneName = "Game";
    [SerializeField] private GameObject loadingPanel;
    [SerializeField] private Slider progressBar;

    void Start()
    {
        AudioManager.Instance?.PlayBgm(AudioManager.Instance.menuMusic);
    }

    public void PlayGame()
    {
        StartCoroutine(LoadGameplayAsync());
    }

    private IEnumerator LoadGameplayAsync()
    {
        if(loadingPanel != null)
            loadingPanel.SetActive(true);

        AsyncOperation op = SceneManager.LoadSceneAsync(gameplaySceneName);
        op.allowSceneActivation = false;

        while(!op.isDone)
        {
            float displayProgress = Mathf.Clamp01(op.progress / 0.9f);
            if(progressBar != null) 
                progressBar.value = displayProgress;
            
            if(op.progress >= 0.9f)
            {
                yield return new WaitForSeconds(0.5f);
                op.allowSceneActivation = true;
            }
            yield return null;
        }
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();
    }
}

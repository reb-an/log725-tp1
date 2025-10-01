using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Observable
{
    public static GameManager instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            this.ClearObservers();
            Destroy(this.gameObject);
        }
    }

    void Update()
    {
        if (Input.GetKeyUp(KeyCode.Escape))
        {
            LoadTitleScreen();
        }
    }

    public void LoadMainScene()
    {
        SceneManager.LoadScene(1);
    }

    public void LoadTitleScreen()
    {
        SceneManager.LoadScene(0);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void HandleGameWon()
    {
        instance.NotifyObservers(NotificationType.GAME_WON);
        SoundManager.instance.PlayGameWonSound();
        StartCoroutine(LoadSceneAfterGameWon(1.5f, 0));
    }

    IEnumerator LoadSceneAfterGameWon(float delaySeconds, int sceneIdx)
    {
        yield return new WaitForSeconds(delaySeconds);

        SceneManager.LoadScene(sceneIdx);
    }
}

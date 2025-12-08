using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Observable
{
    private static GameManager instance;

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

    public static GameManager GetInstance()
    {
        return instance;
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
        if (SceneManager.GetActiveScene().buildIndex != 0)
        {
            LoadTitleScreen();
        }
        else
        {
            Application.Quit();
        }
    }

    public void HandleGameWon()
    {
        instance.NotifyObservers(NotificationType.GAME_WON);
        SoundManager.GetInstance().PlayGameWonSound();
        StartCoroutine(LoadSceneAfterGameWon(1.5f, 0));
    }

    IEnumerator LoadSceneAfterGameWon(float delaySeconds, int sceneIdx)
    {
        yield return new WaitForSeconds(delaySeconds);

        SceneManager.LoadScene(sceneIdx);
    }
}

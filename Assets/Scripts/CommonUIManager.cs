using UnityEngine;

public class CommonUIManager : MonoBehaviour
{
    public void QuitGame()
    {
        GameManager.GetInstance().QuitGame();
    }

    public void LoadLevel()
    {
        GameManager.GetInstance().LoadMainScene();
    }

    public void ToggleMute()
    {
        SoundManager.GetInstance().MuteUnmuteGame();
    }
}

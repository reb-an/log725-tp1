using UnityEngine;

public class CommonUIManager : MonoBehaviour
{
    public void QuitGame()
    {
        GameManager.instance.QuitGame();
    }

    public void LoadLevel()
    {
        GameManager.instance.LoadMainScene();
    }

    public void ToggleMute()
    {
        SoundManager.instance.MuteUnmuteGame();
    }
}

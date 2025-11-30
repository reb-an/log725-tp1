using UnityEngine;

public class PlayerManager : MonoBehaviour
{

    void HandleTouchedExitPlatform(Collider2D other)
    {
        if (other.CompareTag("ExitPlatform"))
        {
            GameManager.GetInstance().HandleGameWon();
        }
    }
}

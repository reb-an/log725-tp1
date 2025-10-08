using UnityEngine;
using UnityEngine.UI;

public class SoundButtonManager : MonoBehaviour
{
    [SerializeField]
    private Sprite m_soundOnSprite;

    [SerializeField]
    private Sprite m_soundOffSprite;

    [SerializeField]
    private Image m_buttonIcon;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateIcon();
    }

    public void UpdateIcon()
    {
        m_buttonIcon.sprite = SoundManager.GetInstance().IsMuted()
            ? m_soundOffSprite
            : m_soundOnSprite;
    }
}

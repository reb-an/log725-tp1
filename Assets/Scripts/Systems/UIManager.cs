using UnityEngine;

public class UIManager : MonoBehaviour, IObserver
{
    private InventorySystem _inventorySystem;

    private UI _ui;

    void Awake()
    {
        _ui = null;
    }

    void Start()
    {
        _ui = FindFirstObjectByType<UI>();
        _inventorySystem = FindFirstObjectByType<InventorySystem>();

        if (_inventorySystem)
        {
            _inventorySystem.RegisterObserver(this);
            UpdateInventoryItemsDisplay();
        }

        GameManager.GetInstance().RegisterObserver(this);
        SoundManager.GetInstance().RegisterObserver(this);

        UpdateSoundDisplay();
    }

    void IObserver.UpdateOnNotify(NotificationType notification)
    {
        if (notification == NotificationType.INVENTORY_UPDATED)
        {
            UpdateInventoryItemsDisplay();
        }
        else if (notification == NotificationType.GAME_WON)
        {
            if (_ui.gameWonBanner != null)
            {
                _ui.gameWonBanner.SetActive(true);
            }
        }
        else if (notification == NotificationType.VOLUME_UPDATED)
        {
            UpdateSoundDisplay();
        }
    }

    private void UpdateInventoryItemsDisplay()
    {
        for (int i = 0; i < _ui.counterTexts.Count; i++)
        {
            _ui.counterTexts[i].text = _inventorySystem.ListInventoryItems()[i].Count.ToString();
        }
    }

    private void UpdateSoundDisplay()
    {
        if (_ui.buttonIcon == null)
        {
            _ui = FindFirstObjectByType<UI>();
        }

        _ui.buttonIcon.sprite = SoundManager.GetInstance().IsMuted()
            ? _ui.soundOffSprite
            : _ui.soundOnSprite;
    }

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

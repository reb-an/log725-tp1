using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIManager : CommonUIManager, IObserver
{
    [SerializeField]
    private InventorySystem _inventorySystem;

    [SerializeField]
    private List<TextMeshProUGUI> m_bulletCountsTexts;

    [SerializeField]
    private GameObject m_gameWonBanner;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _inventorySystem = FindFirstObjectByType<InventorySystem>();
        _inventorySystem.RegisterObserver(this);

        UpdateInventoryItemsDisplay();

        GameManager.GetInstance().RegisterObserver(this);
    }

    void IObserver.UpdateOnNotify(NotificationType notification)
    {
        if (notification == NotificationType.INVENTORY_UPDATED)
        {
            UpdateInventoryItemsDisplay();
        }
        else if (notification == NotificationType.GAME_WON)
        {
            if (m_gameWonBanner != null)
            {
                m_gameWonBanner.SetActive(true);
            }
        }
    }

    private void UpdateInventoryItemsDisplay()
    {
        for (int i = 0; i < m_bulletCountsTexts.Count; i++)
        {
            m_bulletCountsTexts[i].text = _inventorySystem.ListInventoryItems()[i].Count.ToString();
        }
    }
}

using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIManager : CommonUIManager, IObserver
{
    [SerializeField]
    private InventoryManager m_inventoryManager;

    [SerializeField]
    private List<TextMeshProUGUI> m_bulletCountsTexts;

    [SerializeField]
    private GameObject m_gameWonBanner;
    private List<InventoryItem> inventoryItems;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_inventoryManager.RegisterObserver(this);

        inventoryItems = m_inventoryManager.GetInventoryItems();

        UpdateInventoryItemsDisplay();

        GameManager.instance.RegisterObserver(this);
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
            m_bulletCountsTexts[i].text = inventoryItems[i].Count.ToString();
        }
    }
}

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour, IObserver
{
    [SerializeField]
    private InventoryManager m_inventoryManager;

    [SerializeField]
    private List<TextMeshProUGUI> m_bulletCountsTexts;

    private List<InventoryItem> inventoryItems;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_inventoryManager.RegisterObserver(this);

        inventoryItems = m_inventoryManager.GetInventoryItems();

        UpdateInventoryItemsDisplay();
    }

    void Update()
    {
        if (Input.GetKeyUp(KeyCode.Escape))
        {
            SceneManager.LoadScene(0);
        }
    }

    void IObserver.UpdateOnNotify(NotificationType notification)
    {
        if (notification == NotificationType.INVENTORY_UPDATED)
        {
            UpdateInventoryItemsDisplay();
        }
    }

    private void UpdateInventoryItemsDisplay()
    {
        for (int i = 0; i < m_bulletCountsTexts.Count; i++)
        {
            m_bulletCountsTexts[i].text = inventoryItems[i].Count.ToString();
        }
    }

    public void ReloadLevel()
    {
        SceneManager.LoadScene(1);
    }

    public void MuteUnmuteGame()
    {
        SoundManager.instance.MuteUnmuteGame();
    }
}

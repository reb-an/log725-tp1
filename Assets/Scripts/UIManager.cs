using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour, IObserver
{
    [SerializeField] private InventoryManager m_inventoryManager;
    [SerializeField] private List<TextMeshProUGUI> m_bulletCountsTexts;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_inventoryManager.RegisterObserver(this);

        List<InventoryItem> items = m_inventoryManager.GetInventoryItems();
        for (int i = 0; i < m_bulletCountsTexts.Count; i++)
        {
            m_bulletCountsTexts[i].text = items[i].Count.ToString();
        }

    }

    // Update is called once per frame
    void Update()
    {

    }

    void IObserver.UpdateOnNotify(NotificationType notification, object value)
    {
        if (notification == NotificationType.INVENTORY_UPDATED)
        {
            InventoryItem item = (InventoryItem)value;
            m_bulletCountsTexts[(int)item.GetItemID()].text = item.Count.ToString();
            Debug.Log("Update. Current: " + item.GetItemID());
            // for (int i = 0; i < m_bulletCountsTexts.Count; i++)
            // {
            //     m_bulletCountsTexts[i].text = 
            // }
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

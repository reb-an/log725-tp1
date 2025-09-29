using System;
using System.Collections.Generic;
using UnityEngine;

public enum ItemType
{
    BULLET_RED,
    BULLET_GREEN,
    BULLET_BLUE,
}

public interface IUsable
{
    public void Use();
    public void Add();
}

[Serializable]
public class InventoryItem
{
    [SerializeField]
    private ItemType ItemID;

    [SerializeField]
    public int Count;

    public ItemType GetItemID()
    {
        return ItemID;
    }
}

public class InventoryManager : Observable
{
    [SerializeField]
    private List<InventoryItem> m_inventory;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() { }

    public List<InventoryItem> GetInventoryItems()
    {
        return m_inventory;
    }

    public bool TryUse(ItemType itemType)
    {
        InventoryItem item = m_inventory.Find((item) => item.GetItemID() == itemType);

        if (item.Count > 0)
        {
            item.Count--;
            this.NotifyObservers(NotificationType.INVENTORY_UPDATED, item);
            return true;
        }

        return false;
    }

    public void Add(ItemType itemType)
    {
        InventoryItem item = m_inventory.Find((item) => item.GetItemID() == itemType);
        item.Count++;
        this.NotifyObservers(NotificationType.INVENTORY_UPDATED, item);
    }
}

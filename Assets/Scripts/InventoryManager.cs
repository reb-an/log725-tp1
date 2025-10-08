using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum ItemType
{
    BULLET_RED,
    BULLET_GREEN,
    BULLET_BLUE,
}

public interface IUsable
{
    public ItemType GetItemID();
    public void Add(InventoryManager inventoryManager);
    public bool TryUse(InventoryManager inventoryManager);
}

public class InventoryManager : Observable
{
    [SerializeField]
    private List<BulletStashItem> m_initialBulletInventory;

    private readonly Dictionary<ItemType, IUsable> m_inventory =
        new Dictionary<ItemType, IUsable>();

    public List<IUsable> ListInventoryItems()
    {
        return m_inventory.Values.ToList();
    }

    void Start()
    {
        foreach (var item in m_initialBulletInventory)
        {
            m_inventory.Add(item.GetItemID(), item);
        }
    }

    public bool TryUse(ItemType itemType)
    {
        return m_inventory[itemType].TryUse(this);
    }

    public void Add(ItemType itemType)
    {
        m_inventory[itemType].Add(this);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum ItemType
{
    BULLET_RED,
    BULLET_GREEN,
    BULLET_BLUE,
    COIN,
}

public class InventorySystem : Observable
{
    [NonSerialized]
    public Inventory inventory;

    [NonSerialized]
    public ProjectileSystem projectileSystem;

    void Start()
    {
        projectileSystem = FindFirstObjectByType<ProjectileSystem>();

        inventory = FindFirstObjectByType<Inventory>();

        foreach (var item in inventory.initialItems)
        {
            inventory.items.Add(item.itemData.itemType, item);
        }
    }

    public List<ItemInventoryStash> ListInventoryItems()
    {
        return inventory.items.Values.ToList();
    }

    public bool TryUse(ItemType itemType)
    {
        ItemInventoryStash itemInventoryStash = inventory.items[itemType];

        if (itemInventoryStash.Count <= 0)
            return false;

        itemInventoryStash.Count--;

        var strategy = ItemFactory.CreateItemStrategy(itemInventoryStash.itemData);

        strategy.OnUse(this, itemInventoryStash.itemData);

        NotifyObservers(NotificationType.INVENTORY_UPDATED);

        return true;
    }

    public void Add(ItemSO itemData)
    {
        inventory.items[itemData.itemType].Count++;
        inventory.items[itemData.itemType].itemData = itemData;

        var strategy = ItemFactory.CreateItemStrategy(itemData);

        strategy.OnAdd(itemData);

        NotifyObservers(NotificationType.INVENTORY_UPDATED);
    }

    void Update()
    {
        WatchForInput();
    }

    void WatchForInput()
    {
        if (Input.GetKeyUp(KeyCode.Z))
        {
            Shoot(ItemType.BULLET_RED);
        }
        else if (Input.GetKeyUp(KeyCode.X))
        {
            Shoot(ItemType.BULLET_GREEN);
        }
        else if (Input.GetKeyUp(KeyCode.C))
        {
            Shoot(ItemType.BULLET_BLUE);
        }
    }

    void Shoot(ItemType itemType)
    {
        TryUse(itemType);
    }

    public void PickUpItem(Collider2D collectedItem)
    {
        Add(collectedItem.GetComponent<Item>().itemData);

        Destroy(collectedItem.gameObject);
    }
}

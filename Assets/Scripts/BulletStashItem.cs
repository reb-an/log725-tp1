using System;
using UnityEngine;

[Serializable]
public class BulletStashItem : IUsable
{
    [SerializeField]
    private ItemType m_itemID;

    public int Count;

    [SerializeField]
    private Rigidbody2D m_projectilePrefab;

    public ItemType GetItemID()
    {
        return m_itemID;
    }

    public void Add(InventoryManager inventoryManager)
    {
        Count++;

        SoundManager.GetInstance().PlayPlayerPickUpSound();

        inventoryManager.NotifyObservers(NotificationType.INVENTORY_UPDATED);
    }

    public bool TryUse(InventoryManager inventoryManager)
    {
        if (Count > 0)
        {
            Count--;

            Rigidbody2D instance = UnityEngine.Object.Instantiate(
                m_projectilePrefab,
                inventoryManager.transform.position,
                inventoryManager.transform.rotation
            );

            instance.linearVelocity = inventoryManager.transform.right * 25f;

            SoundManager.GetInstance().PlayPlayerShootSound();

            inventoryManager.NotifyObservers(NotificationType.INVENTORY_UPDATED);

            return true;
        }

        return false;
    }
}

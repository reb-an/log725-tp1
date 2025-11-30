using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum ItemType
{
    BULLET_RED,
    BULLET_GREEN,
    BULLET_BLUE,
}

public class InventorySystem : Observable
{
    private Inventory _inventory;
    private ProjectileSystem _projectileSystem;

    void Start()
    {
        _projectileSystem = FindFirstObjectByType<ProjectileSystem>();

        _inventory = FindFirstObjectByType<Inventory>();

        foreach (var item in _inventory.initialItems)
        {
            _inventory.items.Add(item.Type, item);
        }
    }

    public List<BulletStashItem> ListInventoryItems()
    {
        return _inventory.items.Values.ToList();
    }

    public bool TryUse(ItemType itemType)
    {
        if (_inventory.items[itemType].Count <= 0)
            return false;

        _inventory.items[itemType].Count--;

        _projectileSystem.Instantiate(
            _inventory.items[itemType].actionPrefab,
            _inventory.transform
        );

        // Rigidbody2D instance = Instantiate(
        //     _inventory.items[itemType].actionPrefab,
        //     _inventory.transform.position,
        //     _inventory.transform.rotation
        // );

        // instance.linearVelocity = _inventory.transform.right * 25f;

        // SoundManager.GetInstance().PlayPlayerShootSound();

        NotifyObservers(NotificationType.INVENTORY_UPDATED);

        return true;
    }

    public void Add(ItemType itemType)
    {
        _inventory.items[itemType].Count++;

        SoundManager.GetInstance().PlayPlayerPickUpSound();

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

    public void PickUpBullet(ItemType itemType, Collider2D ammo)
    {
        Add(itemType);

        Destroy(ammo.gameObject);
    }
}

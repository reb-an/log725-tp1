using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public InventoryManager m_inventoryManager;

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
        m_inventoryManager.TryUse(itemType);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        HandleBulletPickUp(other);
        HandleTouchedExitPlatform(other);
    }

    void HandleBulletPickUp(Collider2D other)
    {
        if (other.CompareTag("RedBullet"))
        {
            PickUpBullet(ItemType.BULLET_RED, other);
        }
        else if (other.CompareTag("BlueBullet"))
        {
            PickUpBullet(ItemType.BULLET_BLUE, other);
        }
        else if (other.CompareTag("GreenBullet"))
        {
            PickUpBullet(ItemType.BULLET_GREEN, other);
        }
    }

    void PickUpBullet(ItemType itemType, Collider2D ammo)
    {
        m_inventoryManager.Add(itemType);
        Destroy(ammo.gameObject);
    }

    void HandleTouchedExitPlatform(Collider2D other)
    {
        if (other.CompareTag("ExitPlatform"))
        {
            GameManager.GetInstance().HandleGameWon();
        }
    }
}

using UnityEngine;

public class PlayerCollisionSystem : MonoBehaviour
{
    private PlayerCollision _playerCollision;
    private InventorySystem _inventorySystem;

    void Start()
    {
        _playerCollision = FindFirstObjectByType<PlayerCollision>();
        _inventorySystem = FindFirstObjectByType<InventorySystem>();
    }

    void FixedUpdate()
    {
        if (!_playerCollision.didTouchObject)
            return;

        HandleTouchedExitPlatform(_playerCollision.touchedObject);
        HandleBulletPickUp(_playerCollision.touchedObject);
    }

    void HandleTouchedExitPlatform(Collider2D other)
    {
        if (other.CompareTag("ExitPlatform"))
        {
            GameManager.GetInstance().HandleGameWon();
        }
    }

    void HandleBulletPickUp(Collider2D other)
    {
        if (other.CompareTag("RedBullet"))
        {
            _inventorySystem.PickUpBullet(ItemType.BULLET_RED, other);
        }
        else if (other.CompareTag("BlueBullet"))
        {
            _inventorySystem.PickUpBullet(ItemType.BULLET_BLUE, other);
        }
        else if (other.CompareTag("GreenBullet"))
        {
            _inventorySystem.PickUpBullet(ItemType.BULLET_GREEN, other);
        }
    }
}

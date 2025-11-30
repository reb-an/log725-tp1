using UnityEngine;

public class PlayerCollisionSystem : MonoBehaviour
{
    private Collision _playerCollision;
    private InventorySystem _inventorySystem;

    void Start()
    {
        _playerCollision = GameObject.FindGameObjectWithTag("Player").GetComponent<Collision>();
        _inventorySystem = FindFirstObjectByType<InventorySystem>();
    }

    void FixedUpdate()
    {
        if (_playerCollision.enteredObject == null)
        {
            return;
        }

        HandleBulletPickUp(_playerCollision.enteredObject);
        HandleTouchedExitPlatform(_playerCollision.enteredObject);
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

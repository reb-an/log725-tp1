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

        HandleItemPickUp(_playerCollision.enteredObject);
        HandleTouchedExitPlatform(_playerCollision.enteredObject);
    }

    void HandleTouchedExitPlatform(Collider2D other)
    {
        if (other.CompareTag("ExitPlatform"))
        {
            GameManager.GetInstance().HandleGameWon();
        }
    }

    void HandleItemPickUp(Collider2D other)
    {
        if (other.GetComponent<Item>())
        {
            _inventorySystem.PickUpItem(other);
        }
    }
}

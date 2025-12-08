using UnityEngine;

public class GreenAmmoStrategy : IAmmoStrategy
{
    public void OnAdd()
    {
        SoundManager.GetInstance().PlayPlayerPickUpSound();
    }

    public void OnUse(InventorySystem inventorySystem, ItemSO itemData)
    {
        inventorySystem.projectileSystem.ShootAmmo(
            (AmmoSO)itemData,
            inventorySystem.inventory.transform,
            this
        );
    }

    public bool HandleWallCollision(Collider2D other)
    {
        return other.CompareTag("GreenWall");
    }
}

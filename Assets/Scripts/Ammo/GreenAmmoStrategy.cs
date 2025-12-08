using UnityEngine;

public class GreenAmmoStrategy : IAmmoStrategy
{
    public void OnAdd(ItemSO itemData)
    {
        SoundManager.GetInstance().PlayPlayerSound(itemData.pickUpSfx);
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

using UnityEngine;

public class RedAmmoStrategy : IAmmoStrategy
{
    // public void HandleCollision(Collision collision, GameObject explosionPrefab)
    // {
    //     if (!collision.enteredObject)
    //         return;

    //     if (collision.enteredObject.CompareTag("RedWall"))
    //     {
    //         HandleWallExplosion(collision.enteredObject, explosionPrefab);
    //     }
    // }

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
        return other.CompareTag("RedWall");
    }

    // public string GetAmmoTag()
    // {
    //     return "RedProjectile";
    // }

    // private void HandleWallExplosion(Collider2D wall, GameObject explosionPrefab)
    // {
    //     SoundManager.GetInstance().PlayExplosionSound();

    //     var explosionInstance = Object.Instantiate(
    //         explosionPrefab,
    //         wall.transform.position,
    //         wall.transform.rotation
    //     );

    //     wall.gameObject.SetActive(false);

    //     Object.Destroy(explosionInstance, 0.4f);
    //     Object.Destroy(wall.gameObject, 0.5f);
    // }
}

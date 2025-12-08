using UnityEngine;

public interface IAmmoStrategy : IItemStrategy
{
    bool HandleWallCollision(Collider2D other);
}

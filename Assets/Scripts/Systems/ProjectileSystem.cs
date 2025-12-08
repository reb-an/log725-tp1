using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileSystem : MonoBehaviour
{
    private class ProjectileData
    {
        public Collision collision;
        public IItemStrategy strategy;
    }

    private readonly List<ProjectileData> _projectiles = new List<ProjectileData>();

    [SerializeField]
    private GameObject _explosionPrefab;

    public void ShootAmmo(AmmoSO ammoData, Transform locationTransform, IItemStrategy strategy)
    {
        Rigidbody2D instance = Instantiate(
            ammoData.projectilePrefab,
            locationTransform.position,
            locationTransform.rotation
        );

        instance.linearVelocity = locationTransform.right * 25f;

        SoundManager.GetInstance().PlayPlayerShootSound();

        Collision projectileCollision = instance.GetComponent<Collision>();

        _projectiles.Add(
            new ProjectileData { collision = projectileCollision, strategy = strategy }
        );

        StartCoroutine(DestroyProjectileAfterDelay(projectileCollision, 0.3f));
    }

    IEnumerator DestroyProjectileAfterDelay(Collision projectile, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (projectile)
        {
            var data = _projectiles.Find(p => p.collision == projectile);
            if (data != null)
            {
                _projectiles.Remove(data);
            }

            Destroy(projectile.gameObject);
        }
    }

    void FixedUpdate()
    {
        foreach (var projectileData in _projectiles)
        {
            var collision = projectileData.collision;

            if (!collision.enteredObject)
            {
                continue;
            }

            if (
                ((IAmmoStrategy)projectileData.strategy).HandleWallCollision(
                    collision.enteredObject
                )
            )
            {
                HandleWallExplosion(collision.enteredObject, _explosionPrefab);
            }

            if (!collision.enteredObject.CompareTag("Player"))
            {
                StartCoroutine(DestroyProjectileAfterDelay(collision, 0.017f));
            }
        }
    }

    private void HandleWallExplosion(Collider2D wall, GameObject explosionPrefab)
    {
        SoundManager.GetInstance().PlayExplosionSound();

        var explosionInstance = Instantiate(
            explosionPrefab,
            wall.transform.position,
            wall.transform.rotation
        );

        wall.gameObject.SetActive(false);

        Destroy(explosionInstance, 0.4f);
        Destroy(wall.gameObject, 0.5f);
    }
}

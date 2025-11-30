using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileSystem : MonoBehaviour
{
    private readonly List<Collision> _collisions = new List<Collision>();

    [SerializeField]
    private GameObject _explosionPrefab;

    public void Instantiate(Rigidbody2D prefab, Transform locationTransform)
    {
        Rigidbody2D instance = Instantiate(
            prefab,
            locationTransform.position,
            locationTransform.rotation
        );

        instance.linearVelocity = locationTransform.right * 25f;

        SoundManager.GetInstance().PlayPlayerShootSound();

        Collision projectileCollision = instance.GetComponent<Collision>();
        _collisions.Add(projectileCollision);

        StartCoroutine(DestroyProjectileAfterDelay(projectileCollision, 0.3f));
    }

    IEnumerator DestroyProjectileAfterDelay(Collision projectile, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (projectile)
        {
            _collisions.Remove(projectile);
            Destroy(projectile.gameObject);
        }
    }

    void FixedUpdate()
    {
        foreach (var collision in _collisions)
        {
            bool isRedProjectile = collision.CompareTag("RedProjectile");
            bool isGreenProjectile = collision.CompareTag("GreenProjectile");
            bool isBlueProjectile = collision.CompareTag("BlueProjectile");

            if (
                !collision.enteredObject
                || (!isRedProjectile && !isGreenProjectile && !isBlueProjectile)
            )
            {
                return;
            }

            if (
                (isRedProjectile && collision.enteredObject.CompareTag("RedWall"))
                || (isGreenProjectile && collision.enteredObject.CompareTag("GreenWall"))
                || (isBlueProjectile && collision.enteredObject.CompareTag("BlueWall"))
            )
            {
                HandleWallExplosion(collision.enteredObject);
            }

            if (!collision.enteredObject.CompareTag("Player"))
            {
                StartCoroutine(DestroyProjectileAfterDelay(collision, 0.017f));
            }
        }
    }

    void HandleWallExplosion(Collider2D wall)
    {
        SoundManager.GetInstance().PlayExplosionSound();

        var explosionInstance = Instantiate(
            _explosionPrefab,
            wall.transform.position,
            wall.transform.rotation
        );

        wall.gameObject.SetActive(false);

        Destroy(explosionInstance, 0.4f);

        Destroy(wall.gameObject, 0.5f);
    }
}

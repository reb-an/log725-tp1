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
            Debug.Log(collision.touchedObject);
            if (!collision.touchedObject)
                continue;

            if (
                (
                    collision.CompareTag("RedProjectile")
                    && collision.touchedObject.CompareTag("RedWall")
                )
                || (
                    collision.CompareTag("GreenProjectile")
                    && collision.touchedObject.CompareTag("GreenWall")
                )
                || (
                    collision.CompareTag("BlueProjectile")
                    && collision.touchedObject.CompareTag("BlueWall")
                )
            )
            {
                HandleWallExplosion(collision.touchedObject);
            }
            else if (!collision.touchedObject.CompareTag("Player"))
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

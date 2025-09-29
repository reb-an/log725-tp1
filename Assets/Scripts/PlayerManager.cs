using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public InventoryManager m_inventoryManager;
    public PlayerSoundManager m_soundManager;

    [SerializeField]
    private List<Rigidbody2D> m_projectilePrefabs;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() { }

    // Update is called once per frame
    void Update()
    {
        WatchInput();
    }

    void WatchInput()
    {
        // Attacks
        if (Input.GetKeyUp(KeyCode.Z))
        {
            UseProjectile(ItemType.BULLET_RED);
        }
        else if (Input.GetKeyUp(KeyCode.X))
        {
            UseProjectile(ItemType.BULLET_GREEN);
        }
        else if (Input.GetKeyUp(KeyCode.C))
        {
            UseProjectile(ItemType.BULLET_BLUE);
        }
    }

    void UseProjectile(ItemType itemType)
    {
        if (m_inventoryManager.TryUse(itemType))
        {
            Rigidbody2D instance = Instantiate(
                m_projectilePrefabs[(int)itemType],
                transform.position,
                transform.rotation
            );

            instance.linearVelocity = transform.right * 25f;

            m_soundManager.PlayShootSound();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PickUpBullet(other);
    }

    void PickUpBullet(Collider2D other)
    {
        if (other.CompareTag("RedBullet"))
        {
            m_inventoryManager.Add(ItemType.BULLET_RED);
        }
        else if (other.CompareTag("BlueBullet"))
        {
            m_inventoryManager.Add(ItemType.BULLET_BLUE);
        }
        else if (other.CompareTag("GreenBullet"))
        {
            m_inventoryManager.Add(ItemType.BULLET_GREEN);
        }

        if (
            other.CompareTag("RedBullet")
            || other.CompareTag("BlueBullet")
            || other.CompareTag("GreenBullet")
        )
        {
            Destroy(other.gameObject);
            m_soundManager.PlayPickUpSound();
        }
    }
}

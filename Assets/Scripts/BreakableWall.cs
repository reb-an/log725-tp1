using UnityEngine;

public class BreakableWall : MonoBehaviour
{
    [SerializeField]
    private GameObject m_explosionPrefab;

    [SerializeField]
    private string m_vulnerableTag;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(m_vulnerableTag))
        {
            SoundManager.GetInstance().PlayExplosionSound();

            var explosionInstance = Instantiate(
                m_explosionPrefab,
                transform.position,
                transform.rotation
            );

            this.gameObject.SetActive(false);

            Destroy(explosionInstance, 0.4f);

            Destroy(this.gameObject, 0.5f);
        }
    }
}

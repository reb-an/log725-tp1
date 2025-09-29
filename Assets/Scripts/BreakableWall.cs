using Unity.VisualScripting;
using UnityEngine;

public class BreakableWall : MonoBehaviour
{
    private AudioSource m_audioSource;

    [SerializeField] private AudioClip m_explosionSound_sfx;

    [SerializeField] private GameObject m_explosionPrefab;

    [SerializeField] private string m_vulnerableTag;

    void Start()
    {
        m_audioSource = this.AddComponent<AudioSource>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("000:"+other.name);
        Debug.Log("001:"+other.tag);
        Debug.Log("002:"+m_vulnerableTag);
        if (other.CompareTag(m_vulnerableTag))
        {
            m_audioSource.PlayOneShot(m_explosionSound_sfx);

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

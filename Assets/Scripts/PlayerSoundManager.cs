using Unity.VisualScripting;
using UnityEngine;

public class PlayerSoundManager : MonoBehaviour
{
    [SerializeField]
    private AudioClip m_pickUp_sfx;

    [SerializeField]
    private AudioClip m_shoot_sfx;

    [SerializeField]
    private AudioClip m_hit_sfx;

    private AudioSource m_audioSource;


    void Start()
    {
        m_audioSource = this.AddComponent<AudioSource>();
    }


    public void PlayPickUpSound()
    {
        m_audioSource.PlayOneShot(m_pickUp_sfx);
    }
    
    public void PlayShootSound()
    {
        m_audioSource.PlayOneShot(m_shoot_sfx);
    }

}

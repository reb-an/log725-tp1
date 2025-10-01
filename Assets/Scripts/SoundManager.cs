using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    private AudioSource m_audioSourceMainSoundtrack;
    private AudioSource m_audioSourceEnvironmentSfx;
    private AudioSource m_audioSourcePlayerSfx;

    [Header("General")]
    [SerializeField]
    private AudioClip m_music;

    [SerializeField]
    private AudioClip m_winJingle;

    [Header("Walls SFX")]
    [SerializeField]
    private AudioClip m_explosionSound_sfx;

    [Header("Player SFX")]
    [SerializeField]
    private AudioClip m_pickUp_sfx;

    [SerializeField]
    private AudioClip m_shoot_sfx;

    [SerializeField]
    private AudioClip m_hit_sfx;

    private bool m_isMuted = false;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Set Up Audio Sources

        // Main Soundtrack
        m_audioSourceMainSoundtrack = gameObject.AddComponent<AudioSource>();
        m_audioSourceMainSoundtrack.clip = m_music;
        m_audioSourceMainSoundtrack.loop = true;
        m_audioSourceMainSoundtrack.Play();

        m_audioSourceEnvironmentSfx = gameObject.AddComponent<AudioSource>();
        m_audioSourcePlayerSfx = gameObject.AddComponent<AudioSource>();
    }

    public bool IsMuted()
    {
        return m_isMuted;
    }

    public void MuteUnmuteGame()
    {
        m_isMuted = !m_isMuted;
        Debug.Log("Toggle: "+m_isMuted);
        m_audioSourceMainSoundtrack.mute = !m_audioSourceMainSoundtrack.mute;
        m_audioSourceEnvironmentSfx.mute = !m_audioSourceEnvironmentSfx.mute;
        m_audioSourcePlayerSfx.mute = !m_audioSourcePlayerSfx.mute;
    }

    public void PlayExplosionSound()
    {
        m_audioSourceEnvironmentSfx.PlayOneShot(m_explosionSound_sfx);
    }

    public void PlayPlayerPickUpSound()
    {
        m_audioSourcePlayerSfx.PlayOneShot(m_pickUp_sfx);
    }

    public void PlayPlayerShootSound()
    {
        m_audioSourcePlayerSfx.PlayOneShot(m_shoot_sfx);
    }

    public void PlayPlayerHitSound()
    {
        m_audioSourcePlayerSfx.PlayOneShot(m_hit_sfx);
    }

    public void PlayGameWonSound()
    {
        m_audioSourceMainSoundtrack.PlayOneShot(m_winJingle);
    }
}

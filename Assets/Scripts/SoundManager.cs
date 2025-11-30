using UnityEngine;

public class SoundManager : Observable
{
    private static SoundManager instance;
    private AudioSource m_audioSourceMainSoundtrack;
    private AudioSource m_audioSourceEnvironmentSfx;
    private AudioSource m_audioSourcePlayerSfx;

    [Header("General")]
    [SerializeField]
    private AudioClip m_background_music;

    [SerializeField]
    private AudioClip m_winJingle_music;

    [Header("Walls SFX")]
    [SerializeField]
    private AudioClip m_explosionSound_sfx;

    [Header("Player SFX")]
    [SerializeField]
    private AudioClip m_pickUp_sfx;

    [SerializeField]
    private AudioClip m_shoot_sfx;

    [SerializeField]
    private AudioClip m_metal_click_sfx;

    private bool m_isMuted = false;

    public static SoundManager GetInstance()
    {
        return instance;
    }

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
        m_audioSourceMainSoundtrack = gameObject.AddComponent<AudioSource>();
        m_audioSourceMainSoundtrack.clip = m_background_music;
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
        m_audioSourceMainSoundtrack.mute = !m_audioSourceMainSoundtrack.mute;
        m_audioSourceEnvironmentSfx.mute = !m_audioSourceEnvironmentSfx.mute;
        m_audioSourcePlayerSfx.mute = !m_audioSourcePlayerSfx.mute;
        NotifyObservers(NotificationType.VOLUME_UPDATED);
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

    public void PlaySwitchOffSound()
    {
        m_audioSourceEnvironmentSfx.PlayOneShot(m_metal_click_sfx);
    }

    public void PlayGameWonSound()
    {
        m_audioSourceMainSoundtrack.PlayOneShot(m_winJingle_music);
    }
}

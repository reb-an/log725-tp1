using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    private AudioSource m_audioSourceMainMusic;

    [SerializeField] private AudioClip m_music;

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
        m_audioSourceMainMusic = gameObject.AddComponent<AudioSource>();
        m_audioSourceMainMusic.clip = m_music;
        m_audioSourceMainMusic.loop = true;
        m_audioSourceMainMusic.Play();
    }

    private void MuteUnmuteMainMusic()
    {
        m_audioSourceMainMusic.mute = !m_audioSourceMainMusic.mute;
    }

    public void MuteUnmuteGame()
    {
        MuteUnmuteMainMusic();
    }
}

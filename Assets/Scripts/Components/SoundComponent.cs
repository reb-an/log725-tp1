using UnityEngine;

public class SoundComponent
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
}

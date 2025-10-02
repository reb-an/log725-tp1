using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SpikesSwitch : MonoBehaviour
{
    [SerializeField]
    private Sprite m_switchOn;

    [SerializeField]
    private Sprite m_switchOff;

    [SerializeField]
    private float m_stayTimeToTurnSwitchOff = 2f;

    [SerializeField]
    private float m_timeToDeactivateSpikesCollider = 2f;

    [SerializeField]
    private GameObject m_spikes;

    private SpriteRenderer m_switchImage;

    private bool m_isPlayerOnSwitch = false;
    private bool m_isSwitchOn = true; // player has to turn it off to lower the spikes

    private Coroutine m_activeCoroutine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_switchImage = this.gameObject.GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update() { }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (m_isSwitchOn && other.CompareTag("Player"))
        {
            m_isPlayerOnSwitch = true;
            m_activeCoroutine = StartCoroutine(TrySwitchingOffSpikes());
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (m_isSwitchOn && other.CompareTag("Player"))
        {
            m_isPlayerOnSwitch = false;
            StopCoroutine(m_activeCoroutine);
        }
    }

    IEnumerator TrySwitchingOffSpikes()
    {
        yield return new WaitForSeconds(m_stayTimeToTurnSwitchOff);

        if (m_isPlayerOnSwitch)
        {
            m_isSwitchOn = false;
            Debug.Log("BUYE");
            m_switchImage.sprite = m_switchOff;
            m_spikes.GetComponent<Animator>().SetBool("shouldSwitchOff", true);
            yield return new WaitForSeconds(m_timeToDeactivateSpikesCollider);
            m_spikes.GetComponent<BoxCollider2D>().enabled = false;
        }
    }
}

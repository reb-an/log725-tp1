using System.Collections;
using UnityEngine;

public class TrapSwitch : MonoBehaviour
{
    [SerializeField]
    private Sprite m_switchOn;

    [SerializeField]
    private Sprite m_switchOff;

    [SerializeField]
    private float m_stepTimeForTrapDeactivation;

    [SerializeField]
    private float m_timeToDeactivateTrapCollider;

    [SerializeField]
    private GameObject m_trap;

    [SerializeField]
    private SpriteRenderer m_switchSpriteRenderer;

    private bool m_isPlayerOnSwitch = false;
    private bool m_isSwitchOn = true; // player has to turn it off to lower the spikes
    private Coroutine m_activeCoroutine;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (m_isSwitchOn && other.CompareTag("Player"))
        {
            m_isPlayerOnSwitch = true;

            m_activeCoroutine = StartCoroutine(TrySwitchingOffTrap());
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

    IEnumerator TrySwitchingOffTrap()
    {
        yield return new WaitForSeconds(m_stepTimeForTrapDeactivation);

        if (m_isPlayerOnSwitch)
        {
            m_isSwitchOn = false;
            m_switchSpriteRenderer.sprite = m_switchOff;

            m_trap.GetComponent<Animator>().SetBool("shouldSwitchOff", true);

            SoundManager.GetInstance().PlaySwitchOffSound();

            yield return new WaitForSeconds(m_timeToDeactivateTrapCollider);

            m_trap.GetComponent<BoxCollider2D>().enabled = false;
        }
    }
}

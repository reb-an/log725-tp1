using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrapSystem : MonoBehaviour
{
    private TrapSwitch[] _traps;
    private readonly List<Collision> _collisions = new List<Collision>();

    void Start()
    {
        _traps = FindObjectsByType<TrapSwitch>(FindObjectsSortMode.None);

        foreach (var trap in _traps)
        {
            _collisions.Add(trap.GetComponent<Collision>());
        }
    }

    void FixedUpdate()
    {
        foreach (var trap in _traps)
        {
            Collider2D otherEntered = trap.GetComponent<Collision>().enteredObject;
            Collider2D otherExited = trap.GetComponent<Collision>().exitedObject;

            if (otherEntered)
                HandleTriggerEnter(trap, otherEntered);

            if (otherExited)
                HandleTriggerExit(trap, otherExited);
        }
    }

    void HandleTriggerEnter(TrapSwitch trap, Collider2D other)
    {
        if (trap.isSwitchOn && other.CompareTag("Player"))
        {
            trap.isPlayerOnSwitch = true;

            trap.activeCoroutine = StartCoroutine(TrySwitchingOffTrap(trap));
        }
    }

    void HandleTriggerExit(TrapSwitch trap, Collider2D other)
    {
        if (trap.isSwitchOn && other.CompareTag("Player"))
        {
            trap.isPlayerOnSwitch = false;

            StopCoroutine(trap.activeCoroutine);
        }
    }

    IEnumerator TrySwitchingOffTrap(TrapSwitch trap)
    {
        yield return new WaitForSeconds(trap.stepTimeForTrapDeactivation);

        if (trap.isPlayerOnSwitch)
        {
            trap.isSwitchOn = false;
            trap.GetComponent<SpriteRenderer>().sprite = trap.switchOff;

            trap.spikes.GetComponent<Animator>().SetBool("shouldSwitchOff", true);

            SoundManager.GetInstance().PlaySwitchOffSound();

            yield return new WaitForSeconds(trap.timeToDeactivateTrapCollider);

            trap.spikes.GetComponent<BoxCollider2D>().enabled = false;
        }
    }
}

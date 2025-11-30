using System;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class TrapSwitch : MonoBehaviour
{
    public Sprite switchOn;

    public Sprite switchOff;

    public float stepTimeForTrapDeactivation;

    public float timeToDeactivateTrapCollider;

    public GameObject spikes;

    [NonSerialized]
    public bool isPlayerOnSwitch = false;

    [NonSerialized]
    public bool isSwitchOn = true; // player has to turn it off to lower the spikes

    [NonSerialized]
    public Coroutine activeCoroutine;
}

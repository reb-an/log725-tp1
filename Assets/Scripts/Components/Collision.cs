using System;
using UnityEngine;

public class Collision : MonoBehaviour
{
    [NonSerialized]
    public Collider2D enteredObject;

    [NonSerialized]
    public Collider2D exitedObject;

    [NonSerialized]
    public Collider2D prevEnteredCollider;

    [NonSerialized]
    public Collider2D prevExitedCollider;

    void FixedUpdate()
    {
        if (enteredObject != prevEnteredCollider)
        {
            prevEnteredCollider = enteredObject;
        }
        else
        {
            enteredObject = null;
        }

        if (exitedObject != prevExitedCollider)
        {
            prevExitedCollider = exitedObject;
        }
        else
        {
            exitedObject = null;
        }
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        enteredObject = other;
    }

    public void OnTriggerExit2D(Collider2D other)
    {
        exitedObject = other;
    }
}

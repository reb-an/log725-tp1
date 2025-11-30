using System;
using UnityEngine;

public class Collision : MonoBehaviour
{
    [NonSerialized]
    public Collider2D touchedObject;

    [NonSerialized]
    public bool didTouchObject = false;
    private Collider2D _lastTouchedObject;

    void FixedUpdate()
    {
        if (_lastTouchedObject != touchedObject)
        {
            didTouchObject = true;
            _lastTouchedObject = touchedObject;
        }
        else
        {
            didTouchObject = false;
        }
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        touchedObject = other;
    }
}

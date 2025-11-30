using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Movement : MonoBehaviour
{
    public float vitesse = 25f;

    [NonSerialized]
    public Vector2 mouvement,
        direction;
}

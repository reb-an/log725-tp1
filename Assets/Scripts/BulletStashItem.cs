using System;
using UnityEngine;

[Serializable]
public class BulletStashItem
{
    public ItemType Type;

    public int Count;

    public Rigidbody2D actionPrefab;
}

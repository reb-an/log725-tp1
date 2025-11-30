using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public List<BulletStashItem> initialItems;

    [NonSerialized]
    public readonly Dictionary<ItemType, BulletStashItem> items =
        new Dictionary<ItemType, BulletStashItem>();
}

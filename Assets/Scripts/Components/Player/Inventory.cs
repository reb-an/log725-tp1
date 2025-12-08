using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public List<ItemInventoryStash> initialItems;

    [NonSerialized]
    public readonly Dictionary<ItemType, ItemInventoryStash> items =
        new Dictionary<ItemType, ItemInventoryStash>();
}

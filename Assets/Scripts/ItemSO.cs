using UnityEngine;

[CreateAssetMenu(fileName = "ItemSO", menuName = "Scriptable Objects/Items/Basic Item")]
public class ItemSO : ScriptableObject
{
    public ItemType itemType;
    public AudioClip pickUpSfx;
}

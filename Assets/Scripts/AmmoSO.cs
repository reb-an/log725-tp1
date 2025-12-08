using UnityEngine;

[CreateAssetMenu(fileName = "AmmoSO", menuName = "Scriptable Objects/Items/Ammo")]
public class AmmoSO : ItemSO
{
    public Rigidbody2D projectilePrefab;

    public AudioClip shootSfx;
}

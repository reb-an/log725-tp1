using UnityEngine;

public static class ItemFactory
{
    public static IItemStrategy CreateItemStrategy(ItemSO itemData)
    {
        switch (itemData.itemType)
        {
            case ItemType.BULLET_RED:
                return new RedAmmoStrategy();
            case ItemType.BULLET_GREEN:
                return new GreenAmmoStrategy();
            case ItemType.BULLET_BLUE:
                return new BlueAmmoStrategy();
            case ItemType.COIN:
                return new CoinStrategy();
            default:
                Debug.LogWarning(
                    $"Unknown ItemType: {itemData.itemType}. Defaulting to Red strategy."
                );
                return new RedAmmoStrategy();
        }
    }
}

using System;

public class CoinStrategy : IItemStrategy
{
    public void OnAdd(ItemSO itemData)
    {
        SoundManager.GetInstance().PlayPlayerSound(itemData.pickUpSfx);
    }

    public void OnUse(InventorySystem inventorySystem, ItemSO itemData)
    {
        throw new NotImplementedException();
    }
}

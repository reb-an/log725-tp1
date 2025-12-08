public interface IItemStrategy
{
    void OnAdd(ItemSO itemData);
    void OnUse(InventorySystem inventorySystem, ItemSO itemData);
}

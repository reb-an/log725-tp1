public interface IItemStrategy
{
    void OnAdd();
    void OnUse(InventorySystem inventorySystem, ItemSO itemData);
}

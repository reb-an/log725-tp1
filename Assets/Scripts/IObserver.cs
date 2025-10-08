public enum NotificationType
{
    INVENTORY_UPDATED,
    GAME_WON,
}

public interface IObserver
{
    void UpdateOnNotify(NotificationType notification);
}

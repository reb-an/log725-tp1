public enum NotificationType
{
    INVENTORY_UPDATED,
    GAME_WON,
    VOLUME_UPDATED,
}

public interface IObserver
{
    void UpdateOnNotify(NotificationType notification);
}

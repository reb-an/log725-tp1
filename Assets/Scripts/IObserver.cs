public enum NotificationType
{
    INVENTORY_UPDATED,
    RED_BULLETS_COUNT,
    GREEN_BULLETS_COUNT,
    BLUE_BULLETS_COUNT,
    GAME_WON,
}

public interface IObserver
{
    void UpdateOnNotify(NotificationType notification);
}

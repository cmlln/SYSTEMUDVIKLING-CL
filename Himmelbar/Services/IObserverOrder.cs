namespace Himmelbar.Services;

//Observer pattern for order notifikationer.
public interface IObserverOrder
{
    void Subscribe(IOrderObserver observer);
    void Unsubscribe(IOrderObserver observer);
    void Notify(OrderNotification notification);
}

public interface IOrderObserver
{
    void Update(OrderNotification notification);
}

public enum OrderNotificationType
{
    Placed,
    Completed
}

public sealed record OrderNotification(OrderNotificationType Type, int OrderGroupId, int CustomerId);

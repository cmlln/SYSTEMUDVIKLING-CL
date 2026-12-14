namespace Himmelbar.Services;

//Observer pattern for order notifikationer.
public sealed class Observer : IObserverOrder
{
    private static readonly TimeSpan _notificationLifetime = TimeSpan.FromMinutes(5);
    private readonly HashSet<IOrderObserver> _observers = new();
    private readonly List<(OrderNotification Notification, DateTimeOffset CreatedAt)> recentNotifications = new();
    private readonly object observersLock = new();

    public void Subscribe(IOrderObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        OrderNotification[] notifications;
        lock (observersLock)
        {
            RemoveExpiredNotifications();
            _observers.Add(observer);
            notifications = recentNotifications.Select(item => item.Notification).ToArray();
        }

        foreach (OrderNotification notification in notifications)
        {
            observer.Update(notification);
        }
    }

    public void Unsubscribe(IOrderObserver observer)
    {
        lock (observersLock)
        {
            _observers.Remove(observer);
        }
    }

    public void Notify(OrderNotification notification)
    {
        IOrderObserver[] subscribers;
        lock (observersLock)
        {
            RemoveExpiredNotifications();
            recentNotifications.Add((notification, DateTimeOffset.UtcNow));
            subscribers = _observers.ToArray();
        }

        foreach (IOrderObserver subscriber in subscribers)
        {
            subscriber.Update(notification);
        }
    }

    private void RemoveExpiredNotifications()
    {
        DateTimeOffset expirationTime = DateTimeOffset.UtcNow - _notificationLifetime;
        recentNotifications.RemoveAll(item => item.CreatedAt < expirationTime);
    }
}


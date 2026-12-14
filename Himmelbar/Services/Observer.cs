namespace Himmelbar.Services;

//Observer pattern for order notifikationer.
public sealed class Observer : IObserverOrder
{
    private static readonly TimeSpan _notificationLifetime = TimeSpan.FromMinutes(5);
    private readonly HashSet<IOrderObserver> _observers = new();
    private readonly List<(OrderNotification Notification, DateTimeOffset CreatedAt)> _recentNotifications = new();
    private readonly object _observersLock = new();

    public void Subscribe(IOrderObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        OrderNotification[] notifications;
        lock (_observersLock)
        {
            RemoveExpiredNotifications();
            _observers.Add(observer);
            notifications = _recentNotifications.Select(item => item.Notification).ToArray();
        }

        foreach (OrderNotification notification in notifications)
        {
            observer.Update(notification);
        }
    }

    public void Unsubscribe(IOrderObserver observer)
    {
        lock (_observersLock)
        {
            _observers.Remove(observer);
        }
    }

    public void Notify(OrderNotification notification)
    {
        IOrderObserver[] subscribers;
        lock (_observersLock)
        {
            RemoveExpiredNotifications();
            _recentNotifications.Add((notification, DateTimeOffset.UtcNow));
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
        _recentNotifications.RemoveAll(item => item.CreatedAt < expirationTime);
    }
}


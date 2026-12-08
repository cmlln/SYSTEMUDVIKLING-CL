namespace Himmelbar.Services;

public sealed class Observer : IObserverOrder
{
    private readonly HashSet<IOrderObserver> observers = new();
    private readonly object observersLock = new();

    public void Subscribe(IOrderObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        lock (observersLock)
        {
            observers.Add(observer);
        }
    }

    public void Unsubscribe(IOrderObserver observer)
    {
        lock (observersLock)
        {
            observers.Remove(observer);
        }
    }

    public void Notify(OrderNotification notification)
    {
        IOrderObserver[] subscribers;
        lock (observersLock)
        {
            subscribers = observers.ToArray();
        }

        foreach (IOrderObserver subscriber in subscribers)
        {
            subscriber.Update(notification);
        }
    }
}


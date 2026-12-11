namespace Himmelbar.Services;
using Himmelbar.Models;
using Himmelbar.Repositories;

public class OrderService
{
    private readonly OrderRepo orderRepo;
    private readonly Observer orderObserver;

    public OrderService(OrderRepo orderRepo, Observer orderObserver)
    {
        this.orderRepo = orderRepo;
        this.orderObserver = orderObserver;
    }

    public void CreateOrders(IReadOnlyCollection<Order> orders)
    {
        int orderGroupId = orderRepo.CreateOrders(orders);
        orderObserver.Notify(new OrderNotification(
            OrderNotificationType.Placed,
            orderGroupId,
            orders.First().CustomerId));
    }

    public List<Order> GetAllOrders()
    {
        return orderRepo.GetAllOrders();
    }

    public List<Order> GetAllPaidOrders()
    {
        return orderRepo.GetAllPaidOrders();
    }

    public bool MarkOrderCompleted(int orderGroupId)
    {
        bool completed = orderRepo.MarkOrderCompleted(orderGroupId, out int customerId);
        if (completed)
        {
            orderObserver.Notify(new OrderNotification(
                OrderNotificationType.Completed,
                orderGroupId,
                customerId));
        }

        return completed;
    }
}

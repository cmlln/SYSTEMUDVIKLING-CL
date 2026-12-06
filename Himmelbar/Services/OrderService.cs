namespace Himmelbar.Services;
using Himmelbar.Models;
using Himmelbar.Repositories;

public class OrderService
{
    private readonly OrderRepo orderRepo;

    public OrderService(OrderRepo orderRepo)
    {
        this.orderRepo = orderRepo;
    }

    public void CreateOrders(IReadOnlyCollection<Order> orders)
    {
        orderRepo.CreateOrders(orders);
    }

    public List<Order> GetAllOrders()
    {
        return orderRepo.GetAllOrders();
    }

    public bool MarkOrderCompleted(int orderGroupId)
    {
        return orderRepo.MarkOrderCompleted(orderGroupId);
    }
}

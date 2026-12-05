namespace Himmelbar.Services;
using Himmelbar.Models;
using Himmelbar.Repositories;

public class OrderService
{
    OrderRepo orderRepo;

    public OrderService(OrderRepo orderRepo)
    {
        this.orderRepo = orderRepo;
    }

    public IEnumerable<Order> GetAllOrders()
    {
        return orderRepo.ReadOrders();
    }


}

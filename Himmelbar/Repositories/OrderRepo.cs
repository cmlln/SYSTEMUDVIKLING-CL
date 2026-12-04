namespace Himmelbar.Repositories;

using Himmelbar.Models;
using Himmelbar.DB;
using System.Data;

public class OrderRepo
{
    //Dependency injection for database connection
    IDbFactory dbFactory;

    public OrderRepo(IDbFactory dbFactory)
    {
        this.dbFactory = dbFactory;
    }

    /// <summary>
    /// CRUD:read af order i db.
    /// </summary>
    /// <returns>List med order</returns>
    public List<Order> ReadOrders()
    {
        List<Order> orders = new List<Order>();

        using IDbConnection connection = dbFactory.CreateConnection();

        connection.Open();

        using IDbCommand command = connection.CreateCommand();

        command.CommandText = "SELECT * FROM ORDER";

        using IDataReader reader = command.ExecuteReader();

        //While løkke der kører så længe der er rækker
        while (reader.Read())
        {
            int orderNumber = reader.GetInt32(reader.GetOrdinal("OrderNumber"));
            int tableNumber = reader.GetInt32(reader.GetOrdinal("TableNumber"));

            //Opretter en ny instans med de hentede værdier
            Order order = new Order();
            order.OrderNumber = orderNumber;
            order.TableNumber = tableNumber;

            //Tilføjer til listen
            orders.Add(order);
        }
        return orders;
    }
}

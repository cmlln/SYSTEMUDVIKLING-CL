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
    /// CRUD: create af order i db.
    /// </summary>
    public void CreateOrder(Order order)
    {
        using IDbConnection connection = dbFactory.CreateConnection();

        connection.Open();

        using IDbCommand command = connection.CreateCommand();

        command.CommandText = @"INSERT INTO Order(OrderNumber, TableNumber, CustomerId, EmployeeId) Values (@OrderNumber, @TableNumber, @CustomerId, @EmployeeId)";

        IDbDataParameter orderNumberParameter = command.CreateParameter();
        orderNumberParameter.ParameterName = "@OrderNumber";
        orderNumberParameter.DbType = DbType.Int32;
        orderNumberParameter.Value = order.OrderNumber;
        command.Parameters.Add(orderNumberParameter);

        IDbDataParameter tableNumberParameter = command.CreateParameter();
        tableNumberParameter.ParameterName = "@TableNumber";
        tableNumberParameter.DbType = DbType.Int32;
        tableNumberParameter.Value = order.TableNumber;
        command.Parameters.Add(tableNumberParameter);

        IDbDataParameter customerIdParameter = command.CreateParameter();
        customerIdParameter.ParameterName = "@CustomerId";
        customerIdParameter.DbType = DbType.Int32;
        customerIdParameter.Value = order.CustomerId;
        command.Parameters.Add(customerIdParameter);

        IDbDataParameter employeeIdParameter = command.CreateParameter();
        employeeIdParameter.ParameterName = "@EmployeeId";
        employeeIdParameter.DbType = DbType.Int32;
        employeeIdParameter.Value = order.EmployeeId;
        command.Parameters.Add(employeeIdParameter);

        command.ExecuteNonQuery();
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
            int customerId = reader.GetInt32(reader.GetOrdinal("CustomerId"));
            int employeeId = reader.GetInt32(reader.GetOrdinal("EmployeeId"));

            //Opretter en ny instans med de hentede værdier
            Order order = new Order();
            order.OrderNumber = orderNumber;
            order.TableNumber = tableNumber;
            order.CustomerId = customerId;
            order.EmployeeId = employeeId;

            //Tilføjer til listen
            orders.Add(order);
        }
        return orders;
    }        
}

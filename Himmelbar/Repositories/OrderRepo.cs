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


    /* public void CreateOrder(Order order)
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
    } */

    /// <summary>
    /// CRUD:read af order i db.
    /// </summary>
    /// <returns>List med order</returns>
    public List<Order> GetOrdersbyCostomerId(int customerId)
    {
        List<Order> orders = new List<Order>();

        using IDbConnection connection = dbFactory.CreateConnection();

        connection.Open();

        using IDbCommand command = connection.CreateCommand();

        command.CommandText = "SELECT * FROM ORDER WHERE CustomerId = CustomerId";


        IDbDataParameter customerIdParameter = command.CreateParameter();
        customerIdParameter.ParameterName = "@CustomerId";
        customerIdParameter.DbType = DbType.Int32;
        customerIdParameter.Value = customerId;
        command.Parameters.Add(customerIdParameter);

        using IDataReader reader = command.ExecuteReader();

        //While løkke der kører så længe der er rækker
        while (reader.Read())
        {
            int orderNumber = reader.GetInt32(reader.GetOrdinal("OrderNumber"));
            int tableNumber = reader.GetInt32(reader.GetOrdinal("TableNumber"));
            int employeeId = reader.GetInt32(reader.GetOrdinal("EmployeeId"));

            int? cocktailId = reader.IsDBNull(reader.GetOrdinal("CocktailId"))
                ? null : reader.GetInt32(reader.GetOrdinal("CocktialId"));

            int? foodId = reader.IsDBNull(reader.GetOrdinal("FoodId"))
                    ? null : reader.GetInt32(reader.GetOrdinal("FoodId"));

            //Opretter en ny instans med de hentede værdier
            Order order = new Order();
            order.OrderNumber = orderNumber;
            order.TableNumber = tableNumber;
            order.CustomerId = customerId;
            order.EmployeeId = employeeId;
            order.CocktailId = cocktailId;
            order.FoodId = foodId;

            //Tilføjer til listen
            orders.Add(order);
        }
        return orders;
    }      


    public void CreateOrder(int ordernumber, int tableNumber, int customerId, int employeeId, int? cocktailId, int? foodId)
    {
        using (IDbConnection connection = dbFactory.CreateConnection())
        {
            using (IDbCommand command = connection.CreateCommand())
            {
                command.CommandText =
                    @"INSERT INTO Order
                  (Ordernumber, TableNumber, CustomerId, EmployeeId, cocktailId, FoodId)
                  VALUES
                  (@Ordernumber, @TableNumber, @CustomerId, @EmployeeID, @CocktailId, @FoodId);";

                IDbDataParameter ordernumberParameter = command.CreateParameter();
                ordernumberParameter.ParameterName = "@Ordernumber";
                ordernumberParameter.Value = ordernumber;
                command.Parameters.Add(ordernumberParameter);

                IDbDataParameter tablenumberParameter = command.CreateParameter();
                tablenumberParameter.ParameterName = "@Tablenumber";
                tablenumberParameter.Value = ordernumber;
                command.Parameters.Add(tablenumberParameter);

                IDbDataParameter customerParameter = command.CreateParameter();
                customerParameter.ParameterName = "@CustomerId";
                customerParameter.Value = ordernumber;
                command.Parameters.Add(customerParameter);

                IDbDataParameter employeeParameter = command.CreateParameter();
                employeeParameter.ParameterName = "@EmployeeId";
                employeeParameter.Value = employeeId;
                command.Parameters.Add(employeeParameter);

                IDbDataParameter cocktailParameter = command.CreateParameter();
                cocktailParameter.ParameterName = "@CocktailId";
                cocktailParameter.Value = cocktailId.HasValue
                    ? (object)cocktailId.Value : DBNull.Value;
                command.Parameters.Add(cocktailParameter);

                IDbDataParameter foodParameter = command.CreateParameter();
                foodParameter.ParameterName = "@FoodId";
                foodParameter.Value = foodId.HasValue
                    ? (object)foodId.Value : DBNull.Value;
                command.Parameters.Add(foodParameter);

                command.ExecuteNonQuery();
            }
        }
    } 
}

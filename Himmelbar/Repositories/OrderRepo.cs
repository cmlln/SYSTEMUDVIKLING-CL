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

    public void InitializeOrderGroups()
    {
        using IDbConnection connection = dbFactory.CreateConnection();
        connection.Open();

        using IDbCommand schemaCommand = connection.CreateCommand();
        schemaCommand.CommandText = "PRAGMA table_info([Order]);";
        bool hasOrderGroupId = false;
        using (IDataReader reader = schemaCommand.ExecuteReader())
        {
            while (reader.Read())
            {
                if (string.Equals(reader.GetString(reader.GetOrdinal("name")), "OrderGroupId", StringComparison.OrdinalIgnoreCase))
                {
                    hasOrderGroupId = true;
                    break;
                }
            }
        }

        if (!hasOrderGroupId)
        {
            using IDbCommand alterCommand = connection.CreateCommand();
            alterCommand.CommandText = "ALTER TABLE [Order] ADD COLUMN OrderGroupId INTEGER;";
            alterCommand.ExecuteNonQuery();
        }

        using IDbCommand updateCommand = connection.CreateCommand();
        updateCommand.CommandText = "UPDATE [Order] SET OrderGroupId = Ordernumber WHERE OrderGroupId IS NULL;";
        updateCommand.ExecuteNonQuery();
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

    public void CreateOrders(IReadOnlyCollection<Order> orders)
    {
        ArgumentNullException.ThrowIfNull(orders);
        if (orders.Count == 0)
        {
            throw new ArgumentException("At least one order item is required.", nameof(orders));
        }

        foreach (var order in orders)
        {
            if (order.TableNumber is < 1 or > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(orders), "Table numbers must be between 1 and 100.");
            }

            if (order.CustomerId <= 0 || (!order.CocktailId.HasValue && !order.FoodId.HasValue))
            {
                throw new ArgumentException("Each order item must have a customer and at least one product.", nameof(orders));
            }
        }

        using IDbConnection connection = dbFactory.CreateConnection();
        connection.Open();
        using IDbTransaction transaction = connection.BeginTransaction();
        int? orderGroupId = null;

        foreach (var order in orders)
        {
            using IDbCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = @"INSERT INTO [Order]
                (Tablenumber, _customerId, _employeeId, _cocktailId, _foodId)
                VALUES (@TableNumber, @CustomerId, @EmployeeId, @CocktailId, @FoodId);";

            AddParameter(command, "@TableNumber", DbType.Int32, order.TableNumber);
            AddParameter(command, "@CustomerId", DbType.Int32, order.CustomerId);
            AddParameter(command, "@EmployeeId", DbType.Int32, order.EmployeeId);
            AddParameter(command, "@CocktailId", DbType.Int32, order.CocktailId);
            AddParameter(command, "@FoodId", DbType.Int32, order.FoodId);
            command.ExecuteNonQuery();

            using IDbCommand idCommand = connection.CreateCommand();
            idCommand.Transaction = transaction;
            idCommand.CommandText = "SELECT last_insert_rowid();";
            int insertedOrderNumber = Convert.ToInt32(idCommand.ExecuteScalar());
            if (orderGroupId is null)
            {
                orderGroupId = insertedOrderNumber;
            }

            using IDbCommand groupCommand = connection.CreateCommand();
            groupCommand.Transaction = transaction;
            groupCommand.CommandText = "UPDATE [Order] SET OrderGroupId = @OrderGroupId WHERE Ordernumber = @OrderNumber;";
            AddParameter(groupCommand, "@OrderGroupId", DbType.Int32, orderGroupId.Value);
            AddParameter(groupCommand, "@OrderNumber", DbType.Int32, insertedOrderNumber);
            groupCommand.ExecuteNonQuery();
        }

        transaction.Commit();
    }

    private static void AddParameter(IDbCommand command, string name, DbType type, object? value)
    {
        IDbDataParameter parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.DbType = type;
        parameter.Value = value ?? DBNull.Value;
        command.Parameters.Add(parameter);
    }
}

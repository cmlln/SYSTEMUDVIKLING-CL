namespace Himmelbar.Repositories;

using Himmelbar.Models;
using Himmelbar.DB;
using System.Data;

public class OrderRepo
{
    //Dependency injection for database connection and warehouse stock updates
    private readonly IDbFactory dbFactory;
    private readonly WarehouseRepo warehouseRepo;

    public OrderRepo(IDbFactory dbFactory, WarehouseRepo warehouseRepo)
    {
        this.dbFactory = dbFactory;
        this.warehouseRepo = warehouseRepo;
    }
    
    public void InitializeOrderGroups()
    {
        using IDbConnection connection = dbFactory.CreateConnection();
        connection.Open();

        using IDbCommand schemaCommand = connection.CreateCommand();
        schemaCommand.CommandText = "PRAGMA table_info([Order]);";
        bool hasOrderGroupId = false;
        bool hasIsCompleted = false;
        using (IDataReader reader = schemaCommand.ExecuteReader())
        {
            while (reader.Read())
            {
                string columnName = reader.GetString(reader.GetOrdinal("name"));
                hasOrderGroupId |= string.Equals(columnName, "OrderGroupId", StringComparison.OrdinalIgnoreCase);
                hasIsCompleted |= string.Equals(columnName, "IsCompleted", StringComparison.OrdinalIgnoreCase);
            }
        }

        if (!hasOrderGroupId)
        {
            using IDbCommand alterCommand = connection.CreateCommand();
            alterCommand.CommandText = "ALTER TABLE [Order] ADD COLUMN OrderGroupId INTEGER;";
            alterCommand.ExecuteNonQuery();
        }

        if (!hasIsCompleted)
        {
            using IDbCommand alterCommand = connection.CreateCommand();
            alterCommand.CommandText = "ALTER TABLE [Order] ADD COLUMN IsCompleted INTEGER NOT NULL DEFAULT 0;";
            alterCommand.ExecuteNonQuery();
        }

        using IDbCommand checkCommand = connection.CreateCommand();
        checkCommand.CommandText = "SELECT EXISTS (SELECT 1 FROM [Order] WHERE OrderGroupId IS NULL);";
        bool hasUnassignedOrderGroups = Convert.ToInt32(checkCommand.ExecuteScalar()) != 0;

        if (hasUnassignedOrderGroups)
        {
            using IDbCommand updateCommand = connection.CreateCommand();
            updateCommand.CommandText = "UPDATE [Order] SET OrderGroupId = Ordernumber WHERE OrderGroupId IS NULL;";
            updateCommand.ExecuteNonQuery();
        }
    }
            

    public List<Order> GetAllOrders()
    {
        using IDbConnection connection = dbFactory.CreateConnection();
        connection.Open();

        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"SELECT COALESCE(o.OrderGroupId, o.Ordernumber) AS OrderGroupId,
                                       o.Ordernumber AS OrderNumber,
                                       o.Tablenumber AS TableNumber,
                                       o._customerId AS CustomerId,
                                       COALESCE(c.Name, 'Ukendt kunde') AS CustomerName,
                                       o._cocktailId AS CocktailId,
                                       o._foodId AS FoodId,
                                       COALESCE(b.Price, 0) + COALESCE(f.Price, 0) AS Price,
                                       COALESCE(b.Name || CASE WHEN f.Name IS NOT NULL THEN ', ' || f.Name ELSE '' END,
                                                f.Name, 'Ukendt vare') AS ProductName
                                FROM [Order] o
                                LEFT JOIN Customer c ON c.CustomerId = o._customerId
                                LEFT JOIN Beverage b ON b.BeverageId = o._cocktailId
                                LEFT JOIN Food f ON f.FoodId = o._foodId
                                WHERE COALESCE(o.IsCompleted, 0) = 0
                                ORDER BY OrderGroupId DESC, o.Ordernumber ASC";

        using IDataReader reader = command.ExecuteReader();
        Dictionary<int, Order> ordersByGroup = new();
        while (reader.Read())
        {
            int groupId = reader.GetInt32(reader.GetOrdinal("OrderGroupId"));
            if (!ordersByGroup.TryGetValue(groupId, out Order? order))
            {
                order = new Order
                {
                    OrderGroupId = groupId,
                    OrderNumber = reader.GetInt32(reader.GetOrdinal("OrderNumber")),
                    TableNumber = reader.GetInt32(reader.GetOrdinal("TableNumber")),
                    CustomerId = reader.IsDBNull(reader.GetOrdinal("CustomerId"))
                        ? 0 : reader.GetInt32(reader.GetOrdinal("CustomerId")),
                    CustomerName = reader.GetString(reader.GetOrdinal("CustomerName"))
                };
                ordersByGroup.Add(groupId, order);
            }

            order.Items.Add(new OrderLine
            {
                ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
                Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                CocktailId = reader.IsDBNull(reader.GetOrdinal("CocktailId"))
                    ? null : reader.GetInt32(reader.GetOrdinal("CocktailId")),
                FoodId = reader.IsDBNull(reader.GetOrdinal("FoodId"))
                    ? null : reader.GetInt32(reader.GetOrdinal("FoodId"))
            });
        }

        return ordersByGroup.Values.ToList();
    }

    public List<Order> GetAllPaidOrders()
    {
        using IDbConnection connection = dbFactory.CreateConnection();
        connection.Open();

        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"SELECT COALESCE(o.OrderGroupId, o.Ordernumber) AS OrderGroupId,
                                       o.Ordernumber AS OrderNumber,
                                       o.Tablenumber AS TableNumber,
                                       o._customerId AS CustomerId,
                                       COALESCE(c.Name, 'Ukendt kunde') AS CustomerName,
                                       o._cocktailId AS CocktailId,
                                       o._foodId AS FoodId,
                                       COALESCE(b.Price, 0) + COALESCE(f.Price, 0) AS Price,
                                       COALESCE(b.Name || CASE WHEN f.Name IS NOT NULL THEN ', ' || f.Name ELSE '' END,
                                                f.Name, 'Ukendt vare') AS ProductName
                                FROM [Order] o
                                LEFT JOIN Customer c ON c.CustomerId = o._customerId
                                LEFT JOIN Beverage b ON b.BeverageId = o._cocktailId
                                LEFT JOIN Food f ON f.FoodId = o._foodId
                                ORDER BY OrderGroupId DESC, o.Ordernumber ASC";

        using IDataReader reader = command.ExecuteReader();
        Dictionary<int, Order> ordersByGroup = new();
        while (reader.Read())
        {
            int groupId = reader.GetInt32(reader.GetOrdinal("OrderGroupId"));
            if (!ordersByGroup.TryGetValue(groupId, out Order? order))
            {
                order = new Order
                {
                    OrderGroupId = groupId,
                    OrderNumber = reader.GetInt32(reader.GetOrdinal("OrderNumber")),
                    TableNumber = reader.GetInt32(reader.GetOrdinal("TableNumber")),
                    CustomerId = reader.IsDBNull(reader.GetOrdinal("CustomerId"))
                        ? 0 : reader.GetInt32(reader.GetOrdinal("CustomerId")),
                    CustomerName = reader.GetString(reader.GetOrdinal("CustomerName"))
                };
                ordersByGroup.Add(groupId, order);
            }

            order.Items.Add(new OrderLine
            {
                ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
                Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                CocktailId = reader.IsDBNull(reader.GetOrdinal("CocktailId"))
                    ? null : reader.GetInt32(reader.GetOrdinal("CocktailId")),
                FoodId = reader.IsDBNull(reader.GetOrdinal("FoodId"))
                    ? null : reader.GetInt32(reader.GetOrdinal("FoodId"))
            });
        }

        return ordersByGroup.Values.ToList();
    }

    public bool MarkOrderCompleted(int orderGroupId, out int customerId)
    {
        customerId = 0;
        using IDbConnection connection = dbFactory.CreateConnection();
        connection.Open();
        using IDbTransaction transaction = connection.BeginTransaction();
        bool hasPendingOrders = false;

        using (IDbCommand orderCommand = connection.CreateCommand())
        {
            orderCommand.Transaction = transaction;
            orderCommand.CommandText = @"SELECT _customerId
                                         FROM [Order]
                                         WHERE COALESCE(OrderGroupId, Ordernumber) = @OrderGroupId
                                           AND COALESCE(IsCompleted, 0) = 0";
            AddParameter(orderCommand, "@OrderGroupId", DbType.Int32, orderGroupId);

            using IDataReader reader = orderCommand.ExecuteReader();
            while (reader.Read())
            {
                hasPendingOrders = true;
                if (customerId == 0 && !reader.IsDBNull(reader.GetOrdinal("_customerId")))
                {
                    customerId = reader.GetInt32(reader.GetOrdinal("_customerId"));
                }
            }
        }

        if (!hasPendingOrders)
        {
            return false;
        }

        using IDbCommand completeCommand = connection.CreateCommand();
        completeCommand.Transaction = transaction;
        completeCommand.CommandText = @"UPDATE [Order]
                                        SET IsCompleted = 1
                                        WHERE COALESCE(OrderGroupId, Ordernumber) = @OrderGroupId
                                          AND COALESCE(IsCompleted, 0) = 0";
        AddParameter(completeCommand, "@OrderGroupId", DbType.Int32, orderGroupId);

        bool completed = completeCommand.ExecuteNonQuery() > 0;
        if (completed)
        {
            transaction.Commit();
        }

        return completed;
    }

    public int CreateOrders(IReadOnlyCollection<Order> orders)
    {
        ArgumentNullException.ThrowIfNull(orders);
        if (orders.Count == 0)
        {
            throw new ArgumentException("At least one order item is required.", nameof(orders));
        }
        if (orders.Select(order => order.CustomerId).Distinct().Count() != 1)
        {
            throw new ArgumentException("All items in an order group must belong to the same customer.", nameof(orders));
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

        foreach (var order in orders)
        {
            if (order.CocktailId.HasValue)
            {
                warehouseRepo.UpdateStock(transaction, order.CocktailId.Value);
            }
            if (order.FoodId.HasValue)
            {
                warehouseRepo.UpdateFoodStock(transaction, order.FoodId.Value);
            }
        }

        transaction.Commit();
        return orderGroupId ?? throw new InvalidOperationException("The order group was not created.");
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

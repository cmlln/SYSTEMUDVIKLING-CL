namespace Himmelbar.Repositories;

using Himmelbar.Models;
using Himmelbar.DB;
using System.Data;
using System.Reflection.PortableExecutable;

public class CustomerRepo
{
    //Dependency injection for database connection
    IDbFactory dbFactory;

    public CustomerRepo(IDbFactory dbFactory)
    {
        this.dbFactory = dbFactory;
    }

    /// <summary>
    /// CRUD: create af customer i db.
    /// </summary>
    public void CreateCustomer(Customer customer)
    {
        using IDbConnection connection = dbFactory.CreateConnection();
        connection.Open();
        using IDbCommand command = connection.CreateCommand();

        command.CommandText = @"INSERT INTO Customer(Name, Birthdate, Password, Username, Creditinfo) Values (@Name, @Birthdate, @Password, @Username, @Creditinfo)";

        IDbDataParameter nameParameter = command.CreateParameter();
        nameParameter.ParameterName = "@Name";
        nameParameter.DbType = DbType.String;
        nameParameter.Value = customer.Name;
        command.Parameters.Add(nameParameter);

        IDbDataParameter birhtdateParameter = command.CreateParameter();
        birhtdateParameter.ParameterName = "@Birthdate";
        birhtdateParameter.DbType = DbType.String;
        birhtdateParameter.Value = customer.Birthdate;
        command.Parameters.Add(birhtdateParameter);

        IDbDataParameter passwordParameter = command.CreateParameter();
        passwordParameter.ParameterName = "@Password";
        passwordParameter.DbType = DbType.String;
        passwordParameter.Value = customer.Password;
        command.Parameters.Add(passwordParameter);       

        IDbDataParameter usernameParameter = command.CreateParameter();
        usernameParameter.ParameterName = "@Username";
        usernameParameter.DbType = DbType.String;
        usernameParameter.Value = customer.Username;
        command.Parameters.Add(usernameParameter);

        IDbDataParameter creditinfoParameter = command.CreateParameter();
        creditinfoParameter.ParameterName = "@Creditinfo";
        creditinfoParameter.DbType = DbType.String;
        creditinfoParameter.Value = customer.Creditinfo;
        command.Parameters.Add(creditinfoParameter);

        command.ExecuteNonQuery();
    }

    /// <summary>
    /// CRUD: read af customer i db.
    /// </summary>
    /// <returns>List med customer</returns>
    public List<Customer> ReadCustomer()
    {
        List<Customer> customers = new List<Customer>();

        using IDbConnection connection = dbFactory.CreateConnection();

        connection.Open();

        using IDbCommand command = connection.CreateCommand();

        command.CommandText = "SELECT * FROM CUSTOMER";

        using IDataReader reader = command.ExecuteReader();

        //While løkke der kører så længe der er rækker
        while (reader.Read())
        {
            int customerId = reader.GetInt32(reader.GetOrdinal("CustomerId"));
            string name = reader.GetString(reader.GetOrdinal("Name"));
            string birthdate = reader.GetString(reader.GetOrdinal("Birthdate"));
            string password = reader.GetString(reader.GetOrdinal("Password"));
            string username = reader.GetString(reader.GetOrdinal("Username"));
            string creditinfo = reader.GetString(reader.GetOrdinal("Creditinfo"));

            //Opretter en ny instans med de hentede værdier
            Customer customer = new Customer();
            customer.CustomerId = customerId;
            customer.Name = name;
            customer.Birthdate = birthdate;
            customer.Password = password;
            customer.Username = username;
            customer.Creditinfo = creditinfo;

            //Tilføjer til listen
            customers.Add(customer);
        }
        return customers;
    }

    public Customer? ReadCustomer(int customerId)
    {
        using IDbConnection connection = dbFactory.CreateConnection();
        connection.Open();

        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT CustomerId, Name, Birthdate, Password, Username, Creditinfo FROM Customer WHERE CustomerId = @CustomerId";

        IDbDataParameter customerIdParameter = command.CreateParameter();
        customerIdParameter.ParameterName = "@CustomerId";
        customerIdParameter.DbType = DbType.Int32;
        customerIdParameter.Value = customerId;
        command.Parameters.Add(customerIdParameter);

        using IDataReader reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        return new Customer
        {
            CustomerId = reader.GetInt32(reader.GetOrdinal("CustomerId")),
            Name = reader.GetString(reader.GetOrdinal("Name")),
            Birthdate = reader.GetString(reader.GetOrdinal("Birthdate")),
            Password = reader.GetString(reader.GetOrdinal("Password")),
            Username = reader.GetString(reader.GetOrdinal("Username")),
            Creditinfo = reader.GetString(reader.GetOrdinal("Creditinfo"))
        };
    }

    /// <summary>
    /// CRUD: update af customer i db.
    /// </summary>
    public void UpdateCustomer(int customerId, string name, string birthdate, string password, string username, int creditinfo)
    {

        using IDbConnection connection = dbFactory.CreateConnection();
        connection.Open();
        using IDbCommand command = connection.CreateCommand();

        command.CommandText = @"UPDATE Customer SET Name = @Name, Birthdate = @Birthdate, Password = @Password, Username = @Username, Creditinfo = @Creditinfo WHERE CustomerId = @CustomerId";

        IDbDataParameter CustomerIdParameter = command.CreateParameter();
        CustomerIdParameter.ParameterName = "@CustomerId";
        CustomerIdParameter.DbType = DbType.Int32;
        CustomerIdParameter.Value = customerId;
        command.Parameters.Add(CustomerIdParameter);

        IDbDataParameter NameParameter = command.CreateParameter();
        NameParameter.ParameterName = "@Name";
        NameParameter.DbType = DbType.String;
        NameParameter.Value = name;
        command.Parameters.Add(NameParameter);

        IDbDataParameter BirthdateParameter = command.CreateParameter();
        BirthdateParameter.ParameterName = "@Birthdate";
        BirthdateParameter.DbType = DbType.String;
        BirthdateParameter.Value = birthdate;
        command.Parameters.Add(BirthdateParameter);

        IDbDataParameter PasswordParameter = command.CreateParameter();
        PasswordParameter.ParameterName = "@Password";
        PasswordParameter.DbType = DbType.String;
        PasswordParameter.Value = password;
        command.Parameters.Add(PasswordParameter);

        IDbDataParameter UsernameParameter = command.CreateParameter();
        UsernameParameter.ParameterName = "@Username";
        UsernameParameter.DbType = DbType.String;
        UsernameParameter.Value = username;
        command.Parameters.Add(UsernameParameter);

        IDbDataParameter CreditinfoParameter = command.CreateParameter();
        CreditinfoParameter.ParameterName = "@Creditinfo";
        CreditinfoParameter.DbType = DbType.String;
        CreditinfoParameter.Value = creditinfo;
        command.Parameters.Add(CreditinfoParameter);
    }

    /// <summary>
    /// CRUD: delete af customer i db.
    /// </summary>
    public void DeleteCustomer(int customerId)
    {
        using IDbConnection connection = dbFactory.CreateConnection();
        connection.Open();
        using IDbCommand command = connection.CreateCommand();

        command.CommandText = @"DELETE FROM Customer WHERE CustomerId = @CustomerId";

        IDbDataParameter CustomerIdParameter = command.CreateParameter();
        CustomerIdParameter.ParameterName = "@CustomerId";
        CustomerIdParameter.Value = customerId;
        command.Parameters.Add(CustomerIdParameter);

        command.ExecuteNonQuery();
    }

    /// <summary>
    /// CRUD: read af orders i db ud fra customerId.
    /// </summary>
    /// <returns>List med orders</returns>
    /*public List<Order> GetOrdersById(int customerId)
    {
        List<Order> orders = new List<Order>();

        using IDbConnection connection = dbFactory.CreateConnection();

        connection.Open();

        using IDbCommand command = connection.CreateCommand();

        command.CommandText = @"SELECT * FROM [Order] WHERE CustomerId = @CustomerId";

        IDbDataParameter idParameter = command.CreateParameter();
        idParameter.ParameterName = "@CustomerId";
        idParameter.DbType = DbType.Int32;
        idParameter.Value = customerId;
        command.Parameters.Add(idParameter);

        using IDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            Order order = new Order();

            int orderNumber = reader.GetInt32(reader.GetOrdinal("OrderNumber"));
            int tableNumber = reader.GetInt32(reader.GetOrdinal("TableNumber"));
            int _customerId = reader.GetInt32(reader.GetOrdinal("CustomerId"));
            int employeeId = reader.GetInt32(reader.GetOrdinal("EmployeeId"));

            order.OrderNumber = orderNumber;
            order.TableNumber = tableNumber;
            order.CustomerId = _customerId;
            order.EmployeeId = employeeId;

            orders.Add(order);
        }
        return orders;
    }*/

    public List<Order> GetOrdersbyCostomerId(int customerId)
    {
        List<Order> orders = new List<Order>();

        using IDbConnection connection = dbFactory.CreateConnection();

        connection.Open();

        using IDbCommand command = connection.CreateCommand();

        command.CommandText = "SELECT * FROM [ORDER] WHERE _customerId = @CustomerId";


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
            
            int? employeeId = reader.IsDBNull(reader.GetOrdinal("_employeeId"))
                ? null : reader.GetInt32(reader.GetOrdinal("_employeeId"));

            int? cocktailId = reader.IsDBNull(reader.GetOrdinal("_cocktailId"))
                ? null : reader.GetInt32(reader.GetOrdinal("_cocktailId"));

            int? foodId = reader.IsDBNull(reader.GetOrdinal("_foodId"))
                    ? null : reader.GetInt32(reader.GetOrdinal("_foodId"));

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
}       
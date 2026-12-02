namespace Himmelbar.Repositories;

using Himmelbar.Models;
using Himmelbar.DB;
using System.Data;
using System.Reflection.PortableExecutable;

public class CustomerRepo
{
    //Dependency injection for database connection
    IDbFactory dbFactory;

    public CustomerRepo(IDbFactory dbeFactory)
    {
        this.dbFactory = dbFactory;
    }

    /// <summary>
    /// CRUD: create af customer i db.
    /// </summary>
    public void CreateUser(Customer customer)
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
            DateOnly birthdate = DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("Birthdate")));
            string password = reader.GetString(reader.GetOrdinal("Password"));
            string username = reader.GetString(reader.GetOrdinal("Username"));
            int creditinfo = reader.GetInt32(reader.GetOrdinal("Creditinfo"));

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


}

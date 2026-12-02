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

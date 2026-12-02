namespace Himmelbar.Repositories;

using Himmelbar.Models;
using Himmelbar.DB;
using System.Data;
using System.Reflection.PortableExecutable;

public class EmployeeRepo
{
    //Dependency injection for database connection
    IDbFactory dbFactory;

    public EmployeeRepo(IDbFactory dbeFactory)
    {
        this.dbFactory = dbFactory;
    }

    /// <summary>
    /// CRUD:read af employee i db.
    /// </summary>
    /// <returns>List med employees</returns>
    public List<Employee> ReadEmployee()
    {
        List<Employee> employees = new List<Employee>();

        using IDbConnection connection = dbFactory.CreateConnection();

        connection.Open();

        using IDbCommand command = connection.CreateCommand();

        command.CommandText = "SELECT * FROM EMPLOYEE";

        using IDataReader reader = command.ExecuteReader();

        //While løkke der kører så længe der er rækker
        while (reader.Read())
        {
            string name = reader.GetString(reader.GetOrdinal("Name"));
            int employeeId = reader.GetInt32(reader.GetOrdinal("EmployeeId"));
            string username = reader.GetString(reader.GetOrdinal("Username"));
            string password = reader.GetString(reader.GetOrdinal("Password"));

            //Opretter en ny instans med de hentede værdier
            Employee employee = new Employee();
            employee.Name = name;
            employee.EmployeeId = employeeId;            
            employee.Username = username;
            employee.Password = password;

            //Tilføjer til listen
            employees.Add(employee);
        }
        return employees;
    }
}

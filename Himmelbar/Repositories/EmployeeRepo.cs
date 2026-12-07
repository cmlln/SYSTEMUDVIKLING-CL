namespace Himmelbar.Repositories;

using Himmelbar.Models;
using Himmelbar.DB;
using System.Data;
using System.Reflection.PortableExecutable;

public class EmployeeRepo
{
    //Dependency injection for database connection
    IDbFactory dbFactory;

    public EmployeeRepo(IDbFactory dbFactory)
    {
        this.dbFactory = dbFactory;
    }

    /// <summary>
    /// CRUD:read af employee i db.
    /// </summary>
    /// <returns>List med employees</returns>
    public EmployeeProfile? ReadEmployeeProfile(int employeeId)
    {
        using IDbConnection connection = dbFactory.CreateConnection();
        connection.Open();

        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT EmployeeId, Name FROM Employee WHERE EmployeeId = @EmployeeId";

        IDbDataParameter employeeIdParameter = command.CreateParameter();
        employeeIdParameter.ParameterName = "@EmployeeId";
        employeeIdParameter.DbType = DbType.Int32;
        employeeIdParameter.Value = employeeId;
        command.Parameters.Add(employeeIdParameter);

        using IDataReader reader = command.ExecuteReader();
        return reader.Read()
            ? new EmployeeProfile(
                reader.GetInt32(reader.GetOrdinal("EmployeeId")),
                reader.GetString(reader.GetOrdinal("Name")))
            : null;
    }

    //Admin funktion til at læse alle employees fra databasen og returnere dem som en liste af EmployeeDirectoryEntry objekter
    public List<EmployeeDirectoryEntry> ReadEmployeesForAdmin()
    {
        List<EmployeeDirectoryEntry> employees = new();

        using IDbConnection connection = dbFactory.CreateConnection();
        connection.Open();

        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT EmployeeId, Name, Username FROM Employee ORDER BY EmployeeId";

        using IDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            employees.Add(new EmployeeDirectoryEntry(
                reader.GetInt32(reader.GetOrdinal("EmployeeId")),
                reader.GetString(reader.GetOrdinal("Name")),
                reader.GetString(reader.GetOrdinal("Username"))));
        }

        return employees;
    }

    //Funktion til at læse alle employees fra databasen og returnere dem som en liste af Employee objekter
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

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
}

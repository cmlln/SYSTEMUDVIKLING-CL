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
}

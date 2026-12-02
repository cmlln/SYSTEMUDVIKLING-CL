namespace Himmelbar.Repositories;

using Himmelbar.Models;
using Himmelbar.DB;
using System.Data;
using System.Reflection.PortableExecutable;

public class OwnerRepo
{
    //Dependency injection for database connection
    IDbFactory dbFactory;

    public OwnerRepo(IDbFactory dbeFactory)
    {
        this.dbFactory = dbFactory;
    }


}

namespace Himmelbar.Repositories;

using Himmelbar.Models;
using Himmelbar.DB;
using System.Data;
using System.Reflection.PortableExecutable;

public class OwnerRepo
{
    //Dependency injection for database connection
    IDbFactory dbFactory;

    public OwnerRepo(IDbFactory dbFactory)
    {
        this.dbFactory = dbFactory;
    }

    /// <summary>
    /// CRUD:read af owner i db.
    /// </summary>
    /// <returns>List med owners/admin</returns>
    public List<Owner> ReadOwner()
    {
        List<Owner> owners = new List<Owner>();
                
        using IDbConnection connection = dbFactory.CreateConnection();

        connection.Open();

        using IDbCommand command = connection.CreateCommand();
               
        command.CommandText = "SELECT * FROM OWNER";

        using IDataReader reader = command.ExecuteReader();

        //While løkke der kører så længe der er rækker
        while (reader.Read())
        {       
            string username = reader.GetString(reader.GetOrdinal("Username"));
            string password = reader.GetString(reader.GetOrdinal("Password"));

            //Opretter en ny instans med de hentede værdier
            Owner owner = new Owner();   
            owner.Username = username;
            owner.Password = password;  

            //Tilføjer til listen
            owners.Add(owner);
        }
        return owners;
    }

   

}

using System.Data;

namespace Himmelbar.DB
{
    public interface IDbFactory
    {
        //Metode til at oprette en database forbindelse/dependency injection
        IDbConnection CreateConnection();
    }
}

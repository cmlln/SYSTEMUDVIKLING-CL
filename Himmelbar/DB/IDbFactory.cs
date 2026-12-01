using System.Data;

namespace Himmelbar.DB
{
    public interface IDbFactory
    {
        IDbConnection CreateConnection();
    }
}

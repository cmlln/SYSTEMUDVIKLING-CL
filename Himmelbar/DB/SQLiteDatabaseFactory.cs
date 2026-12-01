using System.Data;
using Microsoft.Data.Sqlite;

namespace Himmelbar.DB
{
    public class SQLiteDatabaseFactory : IDbFactory
    {
        readonly string _connectionString;

        public SQLiteDatabaseFactory(string connectionString)
        {
            _connectionString = connectionString;
        }

        public IDbConnection CreateConnection()
        {
            IDbConnection connection = new SqliteConnection(_connectionString);
            connection.Open();
            return connection;
        }
    }
}

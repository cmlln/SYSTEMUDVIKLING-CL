using System.Data;
using Microsoft.Data.Sqlite;

namespace Himmelbar.DB
{
    public class SQLiteDatabaseFactory : IDbFactory
    {
        //Private felt til at gemme connection string
        readonly string _connectionString;

        //Constructor der tager en connection string som parameter
        public SQLiteDatabaseFactory(string connectionString)
        {
            this._connectionString = $"Data Source={connectionString}";
        }

        //Database forbindelse oprettes og returneres
        public IDbConnection CreateConnection()
        {
            IDbConnection connection = new SqliteConnection(_connectionString);
            connection.Open();
            return connection;
        }
    }
}

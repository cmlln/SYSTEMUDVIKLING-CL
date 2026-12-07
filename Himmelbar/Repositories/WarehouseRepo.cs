using Himmelbar.DB;
using Himmelbar.Models;
using System.Data;

namespace Himmelbar.Repositories
{
    public class WarehouseRepo
    {
        //Dependency injection for database connection
        IDbFactory dbFactory;

        public WarehouseRepo(IDbFactory dbFactory)
        {
            this.dbFactory = dbFactory;
        }

        /// <summary>
        /// CRUD:read af warehouse i db.
        /// </summary>
        /// <returns>List med warehouse</returns>
        public List<Warehouse> ReadWarehouse()
        {
            List<Warehouse> warehouses = new List<Warehouse>();

            using IDbConnection connection = dbFactory.CreateConnection();

            connection.Open();

            using IDbCommand command = connection.CreateCommand();

            command.CommandText = "SELECT * FROM WAREHOUSE";

            using IDataReader reader = command.ExecuteReader();

            //While løkke der kører så længe der er rækker
            while (reader.Read())
            {
                int stock = reader.GetInt32(reader.GetOrdinal("Stock"));
                int warehouseId = reader.GetInt32(reader.GetOrdinal("WarehouseId"));
                string name = reader.GetString(reader.GetOrdinal("Name"));
                int ingredientId = reader.GetInt32(reader.GetOrdinal("_ingredientId"));

                //Opretter en ny instans med de hentede værdier
                Warehouse warehouse = new Warehouse();
                warehouse.Stock = stock;
                warehouse.WarehouseId = warehouseId;
                warehouse.Name = name;
                warehouse.ingredientId = ingredientId;

                //Tilføjer til listen
                warehouses.Add(warehouse);
            }
            return warehouses;
        }

        /// <summary>
        /// CRUD: update af warehouse i db.
        /// </summary>
        public void UpdateWarehouse(int stock, int warehouseId, string name, int ingredientId)
        {

            using IDbConnection connection = dbFactory.CreateConnection();
            connection.Open();
            using IDbCommand command = connection.CreateCommand();

            command.CommandText = @"UPDATE Warehouse SET Stock = @Stock, Name = @Name, IngredientId = @IngredientId WHERE WarehouseId = @WarehouseId";

            IDbDataParameter StockIdParameter = command.CreateParameter();
            StockIdParameter.ParameterName = "@Stock";
            StockIdParameter.DbType = DbType.Int32;
            StockIdParameter.Value = stock;
            command.Parameters.Add(StockIdParameter);

            IDbDataParameter NameParameter = command.CreateParameter();
            NameParameter.ParameterName = "@Name";
            NameParameter.DbType = DbType.String;
            NameParameter.Value = name;
            command.Parameters.Add(NameParameter);

            IDbDataParameter ingredientParameter = command.CreateParameter();
            ingredientParameter.ParameterName = "@IngredientId";
            ingredientParameter.DbType = DbType.Int32;
            ingredientParameter.Value = ingredientId;
            command.Parameters.Add(ingredientParameter);
        }

    }
}

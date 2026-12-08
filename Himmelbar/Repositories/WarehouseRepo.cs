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

        public void UpdateStock(IDbTransaction transaction, int beverageId, int quantity = 1)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
            IDbConnection connection = transaction.Connection
                ?? throw new InvalidOperationException("The stock update transaction has no open connection.");

            List<(int IngredientId, int Amount)> ingredients = new();
            using (IDbCommand recipeCommand = connection.CreateCommand())
            {
                recipeCommand.Transaction = transaction;
                recipeCommand.CommandText = @"SELECT ingredient_id, COUNT(*) * @Quantity AS Amount
                                              FROM ConsistOf
                                              WHERE cocktail_id = @BeverageId
                                              GROUP BY ingredient_id";
                AddParameter(recipeCommand, "@Quantity", DbType.Int32, quantity);
                AddParameter(recipeCommand, "@BeverageId", DbType.Int32, beverageId);

                using IDataReader reader = recipeCommand.ExecuteReader();
                while (reader.Read())
                {
                    ingredients.Add((
                        reader.GetInt32(reader.GetOrdinal("ingredient_id")),
                        reader.GetInt32(reader.GetOrdinal("Amount"))));
                }
            }

            if (ingredients.Count == 0)
            {
                throw new InvalidOperationException($"Drinken {beverageId} er udsolgt.");
            }

            foreach ((int ingredientId, int amount) in ingredients)
            {
                using IDbCommand stockCommand = connection.CreateCommand();
                stockCommand.Transaction = transaction;
                stockCommand.CommandText = @"UPDATE Warehouse
                                             SET Stock = Stock - @Amount
                                             WHERE _ingredientId = @IngredientId
                                               AND Stock >= @Amount";
                AddParameter(stockCommand, "@Amount", DbType.Int32, amount);
                AddParameter(stockCommand, "@IngredientId", DbType.Int32, ingredientId);

                if (stockCommand.ExecuteNonQuery() != 1)
                {
                    throw new InvalidOperationException(
                        $"Bestil {ingredientId} snarest.");
                }
            }
        }

        private static void AddParameter(IDbCommand command, string name, DbType type, object value)
        {
            IDbDataParameter parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.DbType = type;
            parameter.Value = value;
            command.Parameters.Add(parameter);
        }
    }
}

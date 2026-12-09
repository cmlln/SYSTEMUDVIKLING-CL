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
                warehouse.IngredientId = ingredientId;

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

        /// <summary>
        /// Tilføjer til stock.
        /// </summary>
        public void AddFiveToStock(int warehouseId)
        {
            using IDbConnection connection = dbFactory.CreateConnection();
            connection.Open();
            using IDbCommand command = connection.CreateCommand();
            command.CommandText = "UPDATE Warehouse SET Stock = Stock + 5 WHERE WarehouseId = @WarehouseId";
            AddParameter(command, "@WarehouseId", DbType.Int32, warehouseId);

            if (command.ExecuteNonQuery() != 1)
            {
                throw new InvalidOperationException($"Lagerpost {warehouseId} blev ikke fundet.");
            }
        }

        /// <summary>
        /// Trækker fra db når der laves en drink.
        /// </summary>
        /// <returns></returns>
        public bool CanMakeBeverage(int beverageId, int quantity = 1)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

            using IDbConnection connection = dbFactory.CreateConnection();
            connection.Open();
            using IDbCommand command = connection.CreateCommand();
            command.CommandText = @"SELECT CASE WHEN
                                       EXISTS (SELECT 1 FROM ConsistOf WHERE cocktail_id = @BeverageId)
                                       AND NOT EXISTS (
                                           SELECT 1
                                           FROM (
                                               SELECT ingredient_id, COUNT(*) * @Quantity AS AmountNeeded
                                               FROM ConsistOf
                                               WHERE cocktail_id = @BeverageId
                                               GROUP BY ingredient_id
                                           ) recipe
                                           LEFT JOIN (
                                               SELECT _ingredientId, SUM(Stock) AS Stock
                                               FROM Warehouse
                                               GROUP BY _ingredientId
                                           ) warehouse ON warehouse._ingredientId = recipe.ingredient_id
                                           WHERE warehouse._ingredientId IS NULL
                                              OR warehouse.Stock < recipe.AmountNeeded
                                       )
                                       THEN 1 ELSE 0 END";
            AddParameter(command, "@BeverageId", DbType.Int32, beverageId);
            AddParameter(command, "@Quantity", DbType.Int32, quantity);
            return Convert.ToInt32(command.ExecuteScalar()) == 1;
        }

        /// <summary>
        /// Trækker fra db når der bestilles mad.
        /// </summary>
        public bool CanOrderFood(int foodId, int quantity = 1)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

            using IDbConnection connection = dbFactory.CreateConnection();
            connection.Open();
            using IDbCommand command = connection.CreateCommand();
            command.CommandText = @"SELECT COALESCE(SUM(warehouse.Stock), 0)
                                    FROM Food food
                                    JOIN Warehouse warehouse ON warehouse.Name = food.Name COLLATE NOCASE
                                    WHERE food.FoodId = @FoodId";
            AddParameter(command, "@FoodId", DbType.Int32, foodId);
            return Convert.ToInt32(command.ExecuteScalar()) >= quantity;
        }

        public void UpdateFoodStock(IDbTransaction transaction, int foodId)
        {
            IDbConnection connection = transaction.Connection
                ?? throw new InvalidOperationException("Manglende forbindelse.");
            using IDbCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = @"UPDATE Warehouse
                                    SET Stock = Stock - 1
                                    WHERE WarehouseId = (
                                        SELECT warehouse.WarehouseId
                                        FROM Warehouse warehouse
                                        JOIN Food food ON warehouse.Name = food.Name COLLATE NOCASE
                                        WHERE food.FoodId = @FoodId AND warehouse.Stock > 0
                                        ORDER BY warehouse.WarehouseId
                                        LIMIT 1)";
            AddParameter(command, "@FoodId", DbType.Int32, foodId);

            if (command.ExecuteNonQuery() != 1)
            {
                throw new InvalidOperationException($"Snack {foodId} er udsolgt.");
            }
        }

        /// <summary>
        /// Metode der opdaterer stock count.
        /// </summary>
        public void UpdateStock(IDbTransaction transaction, int beverageId, int quantity = 1)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
            IDbConnection connection = transaction.Connection
                ?? throw new InvalidOperationException("Manglende forbindelse.");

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

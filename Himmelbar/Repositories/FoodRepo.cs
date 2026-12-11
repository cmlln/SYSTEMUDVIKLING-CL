namespace Himmelbar.Repositories;

using Himmelbar.Models;
using Himmelbar.DB;
using System.Data;


public class FoodRepo
{
    //Dependency injection for database connection
    IDbFactory dbFactory;

    public FoodRepo(IDbFactory dbFactory)
    {
        this.dbFactory = dbFactory;
    }

    /// <summary>
    /// CRUD:read af food i db.
    /// </summary>
    /// <returns>List med food</returns>
    public List<Food> ReadFoods()
    {
        List<Food> foods = new List<Food>();

        using IDbConnection connection = dbFactory.CreateConnection();

        connection.Open();

        using IDbCommand command = connection.CreateCommand();

        command.CommandText = "SELECT * FROM FOOD";

        using IDataReader reader = command.ExecuteReader();

        //While løkke der kører så længe der er rækker
        while (reader.Read())
        {
            string description = reader.GetString(reader.GetOrdinal("Description"));
            int foodId = reader.GetInt32(reader.GetOrdinal("FoodId"));            
            string name = reader.GetString(reader.GetOrdinal("Name"));
            decimal price = reader.GetDecimal(reader.GetOrdinal("Price"));

            //Opretter en ny instans med de hentede værdier
            Food food = new Food();
            food.Description = description;
            food.FoodId = foodId;
            food.Name = name;           
            food.Price = price;

            //Tilføjer til listen
            foods.Add(food);
        }
        return foods;
    }

    /// <summary>
    /// CRUD: update af food i db.
    /// </summary>
    public void UpdateFood(Food food)
    {
        using IDbConnection connection = dbFactory.CreateConnection();
        connection.Open();
        using IDbCommand command = connection.CreateCommand();

        command.CommandText = @"UPDATE Food SET Description = @Description, Name = @Name, Price = @Price WHERE FoodId = @FoodId";

        IDbDataParameter descriptionParameter = command.CreateParameter();
        descriptionParameter.ParameterName = "@Description";
        descriptionParameter.DbType = DbType.String;
        descriptionParameter.Value = food.Description;
        command.Parameters.Add(descriptionParameter);

        IDbDataParameter nameParameter = command.CreateParameter();
        nameParameter.ParameterName = "@Name";
        nameParameter.DbType = DbType.String;
        nameParameter.Value = food.Name;
        command.Parameters.Add(nameParameter);

        IDbDataParameter priceParameter = command.CreateParameter();
        priceParameter.ParameterName = "@Price";
        priceParameter.DbType = DbType.Decimal;
        priceParameter.Value = food.Price;
        command.Parameters.Add(priceParameter);

        IDbDataParameter foodIdParameter = command.CreateParameter();
        foodIdParameter.ParameterName = "@FoodId";
        foodIdParameter.DbType = DbType.Int32;
        foodIdParameter.Value = food.FoodId;
        command.Parameters.Add(foodIdParameter);

        command.ExecuteNonQuery();
    }
}

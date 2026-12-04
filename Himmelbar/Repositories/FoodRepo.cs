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
}

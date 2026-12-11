namespace Himmelbar.Repositories;
using Himmelbar.Models;
using Himmelbar.DB;
using System.Data;


    public class BeverageRepo
    {
        //Dependency injection for database connection
         IDbFactory dbFactory;

         public BeverageRepo (IDbFactory dbFactory)
         {
           this.dbFactory = dbFactory;
         }

    /// <summary>
    /// CRUD: update af beverage i db.
    /// </summary>
    public void UpdateBeverage(Beverage beverage)
    {
        using IDbConnection connection = dbFactory.CreateConnection();
        connection.Open();
        using IDbCommand command = connection.CreateCommand();

        command.CommandText = @"UPDATE Beverage SET Description = @Description, Name = @Name, Price = @Price WHERE BeverageId = @BeverageId";

        IDbDataParameter descriptionParameter = command.CreateParameter();
        descriptionParameter.ParameterName = "@Description";
        descriptionParameter.DbType = DbType.String;
        descriptionParameter.Value = beverage.Description;
        command.Parameters.Add(descriptionParameter);

        IDbDataParameter nameParameter = command.CreateParameter();
        nameParameter.ParameterName = "@Name";
        nameParameter.DbType = DbType.String;
        nameParameter.Value = beverage.Name;
        command.Parameters.Add(nameParameter);

        IDbDataParameter priceParameter = command.CreateParameter();
        priceParameter.ParameterName = "@Price";
        priceParameter.DbType = DbType.Decimal;
        priceParameter.Value = beverage.Price;
        command.Parameters.Add(priceParameter);

        IDbDataParameter beverageIdParameter = command.CreateParameter();
        beverageIdParameter.ParameterName = "@BeverageId";
        beverageIdParameter.DbType = DbType.Int32;
        beverageIdParameter.Value = beverage.BeverageId;
        command.Parameters.Add(beverageIdParameter);

        command.ExecuteNonQuery();
    }

    /// <summary>
    /// CRUD:read af beverages i db.
    /// </summary>
    /// <returns>List med beverages</returns>
    public List<Beverage> ReadBeverages()
    {
        List<Beverage> beverages = new List<Beverage>();

        using IDbConnection connection = dbFactory.CreateConnection();

        connection.Open();

        using IDbCommand command = connection.CreateCommand();

        command.CommandText = "SELECT * FROM BEVERAGE";

        using IDataReader reader = command.ExecuteReader();

        //While løkke der kører så længe der er rækker
        while (reader.Read())
        {
            int beverageId = reader.GetInt32(reader.GetOrdinal("BeverageId"));
            string description = reader.GetString(reader.GetOrdinal("Description"));
            string name = reader.GetString(reader.GetOrdinal("Name"));        
            decimal price = reader.GetDecimal(reader.GetOrdinal("Price"));        

            //Opretter en ny instans med de hentede værdier
            Beverage beverage = new Beverage();
            beverage.BeverageId = beverageId;
            beverage.Description = description;
            beverage.Name = name;            
            beverage.Price = price;

            //Tilføjer til listen
            beverages.Add(beverage);
        }
        return beverages;
    }

}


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

    public void InitializeMenuVisibility()
    {
        using IDbConnection connection = dbFactory.CreateConnection();
        connection.Open();
        using IDbCommand schemaCommand = connection.CreateCommand();
        schemaCommand.CommandText = "PRAGMA table_info(Beverage);";
        bool hasIsHidden = false;
        using (IDataReader reader = schemaCommand.ExecuteReader())
        {
            while (reader.Read())
            {
                hasIsHidden |= string.Equals(reader.GetString(reader.GetOrdinal("name")), "IsHidden", StringComparison.OrdinalIgnoreCase);
            }
        }

        if (!hasIsHidden)
        {
            using IDbCommand alterCommand = connection.CreateCommand();
            alterCommand.CommandText = "ALTER TABLE Beverage ADD COLUMN IsHidden INTEGER NOT NULL DEFAULT 0;";
            alterCommand.ExecuteNonQuery();
        }
    }

    public void SetVisibility(int beverageId, bool isHidden)
    {
        using IDbConnection connection = dbFactory.CreateConnection();
        connection.Open();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "UPDATE Beverage SET IsHidden = @IsHidden WHERE BeverageId = @BeverageId";

        IDbDataParameter hiddenParameter = command.CreateParameter();
        hiddenParameter.ParameterName = "@IsHidden";
        hiddenParameter.DbType = DbType.Boolean;
        hiddenParameter.Value = isHidden;
        command.Parameters.Add(hiddenParameter);

        IDbDataParameter beverageIdParameter = command.CreateParameter();
        beverageIdParameter.ParameterName = "@BeverageId";
        beverageIdParameter.DbType = DbType.Int32;
        beverageIdParameter.Value = beverageId;
        command.Parameters.Add(beverageIdParameter);

        command.ExecuteNonQuery();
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
            bool isHidden = reader.GetBoolean(reader.GetOrdinal("IsHidden"));

            //Opretter en ny instans med de hentede værdier
            Beverage beverage = new Beverage();
            beverage.BeverageId = beverageId;
            beverage.Description = description;
            beverage.Name = name;            
            beverage.Price = price;
            beverage.IsHidden = isHidden;

            //Tilføjer til listen
            beverages.Add(beverage);
        }
        return beverages;
    }

}


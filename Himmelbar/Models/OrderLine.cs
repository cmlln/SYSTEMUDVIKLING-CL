namespace Himmelbar.Models;

public class OrderLine
{
    public string ProductName { get; set; } = "";

    public int? CocktailId { get; set; }

    public int? FoodId { get; set; }
}

namespace Himmelbar.Models;

public class OrderLine
{
    public string ProductName { get; set; } = "";

    public decimal Price { get; set; }

    public int? CocktailId { get; set; }

    public int? FoodId { get; set; }
}

namespace Himmelbar.Services;
using Himmelbar.Models;
using Himmelbar.Repositories;

public class FoodService
{
    FoodRepo foodRepo;

    public FoodService(FoodRepo foodRepo)
    {
        this.foodRepo = foodRepo;
    }

    public IEnumerable<Food> GetAllFood()
    { 
        return foodRepo.ReadFoods();
    }

    public void UpdateFood(Food food)
    {
        foodRepo.UpdateFood(food);
    }

    public void SetVisibility(int foodId, bool isHidden)
    {
        foodRepo.SetVisibility(foodId, isHidden);
    }
}

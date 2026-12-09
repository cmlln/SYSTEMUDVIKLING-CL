namespace Himmelbar.Services;
using Himmelbar.Models;
using Himmelbar.Repositories;

public class WarehouseService
{
    WarehouseRepo warehouseRepo;

    public WarehouseService(WarehouseRepo warehouseRepo)
    {
        this.warehouseRepo = warehouseRepo;
    }

    public List<Warehouse> SeeStock()
    {
        return warehouseRepo.ReadWarehouse();
    }

    public bool CanMakeBeverage(int beverageId, int quantity = 1)
    {
        return warehouseRepo.CanMakeBeverage(beverageId, quantity);
    }

    public bool CanOrderFood(int foodId, int quantity = 1)
    {
        return warehouseRepo.CanOrderFood(foodId, quantity);
    }

    public void UpdateWarehouse(int stock, int warehouseId, string name, int ingredientId)
    {
        warehouseRepo.UpdateWarehouse(stock, warehouseId, name, ingredientId);
    }

    public void AddFiveToStock(int warehouseId)
    {
        warehouseRepo.AddFiveToStock(warehouseId);
    }
}

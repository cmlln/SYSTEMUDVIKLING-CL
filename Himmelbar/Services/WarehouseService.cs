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

    public List<Warehouse> SeeStock(int stock, int warehouseId, string name, int ingredientId)
    {
        return warehouseRepo.ReadWarehouse();
    }

    public void UpdateWarehouse(int stock, int warehouseId, string name, int ingredientId)
    {
        warehouseRepo.UpdateWarehouse(stock, warehouseId, name, ingredientId);
    }

}

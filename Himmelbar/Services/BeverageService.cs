using Himmelbar.Models;
using Himmelbar.Repositories;

namespace Himmelbar.Services
{
    public class BeverageService
    {
        BeverageRepo beverageRepo;

        public BeverageService(BeverageRepo beverageRepo)
        {
            this.beverageRepo = beverageRepo;
        }

        public IEnumerable<Beverage> GetAllBeverages()
        {
            return beverageRepo.ReadBeverages();
        }

        public void UpdateBeverage(Beverage beverage)
        {
            beverageRepo.UpdateBeverage(beverage);
        }

        public void SetVisibility(int beverageId, bool isHidden)
        {
            beverageRepo.SetVisibility(beverageId, isHidden);
        }
    }
}

namespace Himmelbar.Services;
using Himmelbar.Models;
using Himmelbar.Repositories;

public class CustomerService
{
    CustomerRepo customerRepo;

    public CustomerService(CustomerRepo customerRepo)
    {
        this.customerRepo = customerRepo;
    }

    public void CreateCustomer(Customer customer)
    {
        customerRepo.CreateUser(customer);
    }

    public void UpdateCustomer(int customerId, string name, DateOnly birthdate, string password, string username, int creditinfo)
    {
        customerRepo.UpdateCustomer(customerId, name, birthdate, password, username, creditinfo);
    }

    public void DeleteCustomer(int customerId)
    {
        customerRepo.DeleteCustomer(customerId);
    }
}

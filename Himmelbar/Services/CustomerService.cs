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
        customerRepo.CreateCustomer(customer);
    }

    public void UpdateCustomer(int customerId, string name, string birthdate, string password, string username, int creditinfo)
    {
        customerRepo.UpdateCustomer(customerId, name, birthdate, password, username, creditinfo);
    }

    public void DeleteCustomer(int customerId)
    {
        customerRepo.DeleteCustomer(customerId);
    }

    public Customer? GetCustomerById(int customerId)
    {
        return customerRepo.ReadCustomer(customerId);
    }

    public List<Order> GetOrdersbyCostomerId(int customerId)
    {
        return customerRepo.GetOrdersbyCostomerId(customerId);
    }
}

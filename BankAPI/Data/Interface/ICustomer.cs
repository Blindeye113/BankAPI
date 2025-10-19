using BankAPI.Entity;

namespace BankAPI.Data.Interface;

public interface ICustomer
{
    public Customer CreateCustomer(Customer customer);
    public List<Customer> GetCustomers();
    public Customer? GetCustomerById(int id);
}

using BankAPI.Data.Interface;
using BankAPI.Entity;

namespace BankAPI.Data.Repository;

public class CustomerService : ICustomer
{
    public List<Customer> customers = new List<Customer>
    {
        new Customer {
            Id = 1,
            Name = "Arisha Barron"
        },
        new Customer {
            Id = 2,
            Name = "Branden Gibson"
        },
        new Customer {
            Id = 3,
            Name = "Rhonda Church"
        },
        new Customer {
            Id = 4,
            Name = "Georgina Hazel"
        }
    };

    public Customer CreateCustomer(Customer customer)
    {
        customer.Id = customers.Max(c => c.Id) + 1;
        customers.Add(customer);

        return customer;
    }

    public Customer? GetCustomerById(int id)
    {
        var customer = customers.Where(c => c.Id.Equals(id)).FirstOrDefault();

        if (customer is null) return null;

        return customer;
    }

    public List<Customer> GetCustomers()
    {
        return customers;
    }
}

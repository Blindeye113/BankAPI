using BankAPI.Data.Interface;
using BankAPI.Entity;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace BankAPI.Controllers;

[ApiController]
[Route("[controller]")]

public class CustomerController : Controller
{
    private readonly ILogger<CustomerController> _logger;
    private readonly ICustomer _customer;

    /// <summary>
    /// Constructs a CustomerController.
    /// </summary>
    /// <param name="logger">Logger instance for logging events and errors.</param>
    /// <param name="customer">Customer service implementing ICustomer.</param>
    public CustomerController(ILogger<CustomerController> logger, ICustomer customer)
    {
        _logger = logger;
        _customer = customer;
    }

    /// <summary>
    /// Retrieves a customer by their integer Id.
    /// </summary>
    /// <param name="customerId">The integer identifier of the customer.</param>
    /// <returns>
    /// JSON serialized Customer object when found; otherwise a JSON serialized not-found message.
    /// </returns>
    [HttpGet("getcustomer/{customerId}", Name = "GetCustomerById")]
    public string GetCustomerById(int customerId)
    {
        var customer = _customer.GetCustomerById(customerId);

        if (customer is null) return JsonSerializer.Serialize(string.Format("Customer with Id:{0} not found", customerId));

        return JsonSerializer.Serialize(customer);
    }

    /// <summary>
    /// Creates a new customer.
    /// </summary>
    /// <remarks>
    /// The request body should contain a Customer object with required fields populated.
    /// </remarks>
    /// <param name="customer">Customer object to create.</param>
    /// <returns>
    /// JSON serialized success message containing the created customer's name, or an error message when creation fails.
    /// </returns>
    [HttpPost("addcustomer", Name = "CreateCustomer")]
    public string CreateCustomer(Customer customer)
    {
        var addedCustomer = _customer.CreateCustomer(customer);

        if (addedCustomer is null) return JsonSerializer.Serialize("Customer was not added try again");

        return JsonSerializer.Serialize(string.Format("Customer:{0} Added", addedCustomer.Name));
    }

    /// <summary>
    /// Retrieves all customers.
    /// </summary>
    /// <remarks>
    /// Returns a JSON array of Customer objects.
    /// </remarks>
    /// <returns>JSON serialized list of customers.</returns>
    [HttpGet("getcustomers", Name = "GetCustomers")]
    public string GetCustomers()
    {
        return JsonSerializer.Serialize(_customer.GetCustomers());
    }
}

using Moq;
using Microsoft.Extensions.Logging;
using BankAPI.Controllers;
using BankAPI.Data.Interface;
using BankAPI.Entity;
using System.Text.Json;

namespace BankAPI.Tests;

[TestClass]
public class CustomerTest
{
    private Mock<ICustomer> _customerMock;
    private Mock<ILogger<CustomerController>> _loggerMock;
    private CustomerController _controller;

    [TestInitialize]
    public void Setup()
    {
        _customerMock = new Mock<ICustomer>();
        _loggerMock = new Mock<ILogger<CustomerController>>();
        _controller = new CustomerController(_loggerMock.Object, _customerMock.Object);
    }

    [TestMethod]
    public void GetCustomerById_ReturnsNotFoundMessage_WhenCustomerNull()
    {
        // Arrange
        int customerId = 5;
        _customerMock.Setup(c => c.GetCustomerById(customerId)).Returns((Customer?)null);

        // Act
        var resultJson = _controller.GetCustomerById(customerId);
        var result = JsonSerializer.Deserialize<string>(resultJson);

        // Assert
        Assert.AreEqual(string.Format("Customer with Id:{0} not found", customerId), result);
        _customerMock.Verify(c => c.GetCustomerById(customerId), Times.Once);
    }

    [TestMethod]
    public void GetCustomerById_ReturnsSerializedCustomer_WhenFound()
    {
        // Arrange
        int customerId = 7;
        var customer = new Customer { Id = 7, Name = "Jane Doe" };
        _customerMock.Setup(c => c.GetCustomerById(customerId)).Returns(customer);

        // Act
        var resultJson = _controller.GetCustomerById(customerId);
        var result = JsonSerializer.Deserialize<Customer>(resultJson);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(customer.Id, result!.Id);
        Assert.AreEqual(customer.Name, result.Name);
    }

    [TestMethod]
    public void CreateCustomer_ReturnsFailureMessage_WhenCreateReturnsNull()
    {
        // Arrange
        var input = new Customer { Id = 9, Name = "New" };
        _customerMock.Setup(c => c.CreateCustomer(input)).Returns((Customer?)null);

        // Act
        var resultJson = _controller.CreateCustomer(input);
        var result = JsonSerializer.Deserialize<string>(resultJson);

        // Assert
        Assert.AreEqual("Customer was not added try again", result);
        _customerMock.Verify(c => c.CreateCustomer(input), Times.Once);
    }

    [TestMethod]
    public void CreateCustomer_ReturnsAddedMessage_WhenCreateSucceeds()
    {
        // Arrange
        var input = new Customer { Name = "Alice" };
        var created = new Customer { Id = 2, Name = "Alice" };
        _customerMock.Setup(c => c.CreateCustomer(input)).Returns(created);

        // Act
        var resultJson = _controller.CreateCustomer(input);
        var result = JsonSerializer.Deserialize<string>(resultJson);

        // Assert
        Assert.AreEqual(string.Format("Customer:{0} Added", created.Name), result);
        _customerMock.Verify(c => c.CreateCustomer(input), Times.Once);
    }

    [TestMethod]
    public void GetCustomers_ReturnsSerializedList()
    {
        // Arrange
        var list = new List<Customer>
        {
            new Customer { Id = 1, Name = "A" },
            new Customer { Id = 2, Name = "B" }
        };
        _customerMock.Setup(c => c.GetCustomers()).Returns(list);

        // Act
        var resultJson = _controller.GetCustomers();
        var result = JsonSerializer.Deserialize<List<Customer>>(resultJson);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(2, result!.Count);
        _customerMock.Verify(c => c.GetCustomers(), Times.Once);
    }
}

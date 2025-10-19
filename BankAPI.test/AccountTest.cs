using Moq;
using Microsoft.Extensions.Logging;
using BankAPI.Controllers;
using BankAPI.Data.Interface;
using BankAPI.Entity;
using System.Text.Json;

namespace BankAPI.test;

[TestClass]
public sealed class AccountTest
{
    private Mock<IAccount> _accountMock;
    private Mock<ILogger<AccountController>> _loggerMock;
    private AccountController _controller;

    [TestInitialize]
    public void Setup()
    {
        _accountMock = new Mock<IAccount>();
        _loggerMock = new Mock<ILogger<AccountController>>();
        _controller = new AccountController(_loggerMock.Object, _accountMock.Object);
    }

    [TestMethod]
    public void GetAccountBalanceByAccountId_ReturnsBalance()
    {
        // Arrange
        int accountId = 123;
        float balance = 1500.50f;
        _accountMock.Setup(a => a.GetAccountBalanceByAccountId(accountId)).Returns(balance);

        // Act
        var resultJson = _controller.GetAccountBalanceByAccountId(accountId);
        var result = JsonSerializer.Deserialize<float>(resultJson);

        // Assert
        Assert.AreEqual(balance, result);
        _accountMock.Verify(a => a.GetAccountBalanceByAccountId(accountId), Times.Once);
    }

    [TestMethod]
    public void AddAccount_NullAccount_ReturnsNoDetailsMessage()
    {
        // Act
        var resultJson = _controller.AddAccount(null!);
        var result = JsonSerializer.Deserialize<string>(resultJson);

        // Assert
        Assert.AreEqual("No Account Details Submitted", result);
    }

    [TestMethod]
    public void AddAccount_BalanceTooLow_ReturnsMinimumMessage()
    {
        // Arrange
        var account = new Account
        {
            Id = 100,
            Name = "Test",
            AccountNumber = "123213213",
            Balance = 100,
            Password = "TestTTest",
            CusrtomerId = 2
        };

        // Act
        var resultJson = _controller.AddAccount(account);
        var result = JsonSerializer.Deserialize<string>(resultJson);

        // Assert
        Assert.AreEqual(string.Format("Accounnt Must have a at least {0:C}", 500), result);
    }

    [TestMethod]
    public void AddAccount_ValidAccount_ReturnsAddedMessage()
    {
        // Arrange
        var account = new Account
        {
            Id = 101,
            Name = "ACC-001-RAS",
            AccountNumber = "ACC-001",
            Balance = 1000,
            Password = "TestTTest",
            CusrtomerId = 2
        };

        var created = new Account { Id = 101, Name = "ACC-001-RAS", AccountNumber = "ACC-001", Balance = account.Balance, Password = "TestTTest", CusrtomerId = 2 };
        _accountMock.Setup(a => a.CreateAccount(account)).Returns(created);

        // Act
        var resultJson = _controller.AddAccount(account);
        var result = JsonSerializer.Deserialize<string>(resultJson);

        // Assert
        Assert.AreEqual($"Account with Account Number:{created.AccountNumber} was added", result);
        _accountMock.Verify(a => a.CreateAccount(account), Times.Once);
    }

    [TestMethod]
    public void GetAccountBalanceByAccountNumber_ReturnsBalance()
    {
        // Arrange
        string accountNumber = "1261465156AD";
        float balance = 600f;
        _accountMock.Setup(a => a.GetAccountBalanceByAccountNumber(accountNumber)).Returns(balance);

        // Act
        var resultJson = _controller.GetAccountBalanceByAccountNumber(accountNumber);
        var result = JsonSerializer.Deserialize<float>(resultJson);

        // Assert
        Assert.AreEqual(balance, result);
        _accountMock.Verify(a => a.GetAccountBalanceByAccountNumber(accountNumber), Times.Once);
    }

    [TestMethod]
    public void GetAccounts_ReturnsAllAcoount()
    {
        var list = new List<Account>
        {
            new Account {
                Id = 1,
                Name = "Test1",
                AccountNumber = "1AASD1231",
                Balance = 600,
                Password = "Secure",
                CusrtomerId = 1
            },
            new Account {
                Id = 2,
                Name = "Test2",
                AccountNumber = "1AASD1231344",
                Balance = 90000,
                Password = "Secure01",
                CusrtomerId = 1
            }
        };
        _accountMock.Setup(c => c.GetAccounts()).Returns(list);

        var resultJson = _controller.GetAccounts();
        var result = JsonSerializer.Deserialize<List<Account>>(resultJson);

        Assert.IsNotNull(result);
        Assert.AreNotEqual(0, result.Count());
    }
}

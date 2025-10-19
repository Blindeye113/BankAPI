using Moq;
using Microsoft.Extensions.Logging;
using BankAPI.Controllers;
using BankAPI.Data.Interface;
using BankAPI.Entity;
using System.Text.Json;
using BankAPI.Enum;

namespace BankAPI.Tests;

[TestClass]
public class TransactionControllerTests
{
    private Mock<ITransaction> _transactionMock;
    private Mock<ILogger<TransactionController>> _loggerMock;
    private TransactionController _controller;

    [TestInitialize]
    public void Setup()
    {
        _transactionMock = new Mock<ITransaction>();
        _loggerMock = new Mock<ILogger<TransactionController>>();
        _controller = new TransactionController(_loggerMock.Object, _transactionMock.Object);
    }

    [TestMethod]
    public void GetTransactionsByAccountId_ReturnsFormattedValue()
    {
        // Arrange
        int accountId = 1;
        List<Transaction> transactions = new List<Transaction>
        {
            new Transaction {
                Id = 1,
                TransactionDate = DateTimeOffset.Parse("2025-01-10T09:00:00Z"),
                TransactionType = TransactionType.Credit,
                AccountId = 1,
                FromAccountNumber = "EXT-100-ARISHA",
                FromRefference = "Paycheck",
                ToAccountNumber = "1261465156AD",
                ToRefference = "Arisha Barron",
                Amount = 69523.32f
            },
            new Transaction {
                Id = 2,
                TransactionDate = DateTimeOffset.Parse("2025-02-15T11:30:00Z"),
                TransactionType = TransactionType.Debit,
                AccountId = 1,
                FromAccountNumber = "1261465156AD",
                FromRefference = "Rent",
                ToAccountNumber = "EXT-200-BRANDEN",
                ToRefference = "Branden Gibson",
                Amount = 9999
            },
            new Transaction {
                Id = 3,
                TransactionDate = DateTimeOffset.Parse("2025-03-20T08:45:00Z"),
                TransactionType = TransactionType.Credit,
                AccountId = 1,
                FromAccountNumber = "EXT-300-INVOICE",
                FromRefference = "Invoice Payment",
                ToAccountNumber = "1261465156AD",
                ToRefference = "Rhonda Church",
                Amount = 200.99f
            },
            new Transaction {
                Id = 4,
                TransactionDate = DateTimeOffset.Parse("2025-04-05T14:00:00Z"),
                TransactionType = TransactionType.Debit,
                AccountId = 1,
                FromAccountNumber = "1261465156AD",
                FromRefference = "Utilities",
                ToAccountNumber = "EXT-400-GEORGINA",
                ToRefference = "Georgina Hazel",
                Amount = 2500
            }
        };

        _transactionMock.Setup(t => t.GetTransactionsByAccountId(accountId)).Returns(transactions);

        // Act
        var json = _controller.GetTransactionsByAccountId(accountId);
        var result = JsonSerializer.Deserialize<List<Transaction>>(json);

        // Assert
        if (result is null) Assert.Fail("result should not be null");
        var assertToList = transactions.Where(t => t.AccountId.Equals(accountId)).OrderBy(t => t.TransactionDate).ToList();
        Assert.AreEqual(4, result.Count()); // Should Return 4 entries
        _transactionMock.Verify(t => t.GetTransactionsByAccountId(accountId), Times.Once);
    }

    [TestMethod]
    public void GetAllTransaction_ReturnsSerializedList()
    {
        // Arrange
        var list = new List<Transaction>
        {
            new Transaction {
                Id = 1,
                TransactionDate = DateTimeOffset.Parse("2025-01-10T09:00:00Z"),
                TransactionType = TransactionType.Credit,
                AccountId = 1,
                FromAccountNumber = "EXT-100-ARISHA",
                FromRefference = "Paycheck",
                ToAccountNumber = "1261465156AD",
                ToRefference = "Arisha Barron",
                Amount = 100f
            },
            new Transaction {
                Id = 2,
                TransactionDate = DateTimeOffset.Parse("2025-01-10T09:00:00Z"),
                TransactionType = TransactionType.Debit,
                AccountId = 1,
                FromAccountNumber = "EXT-100-ARISHA",
                FromRefference = "Debit",
                ToAccountNumber = "1261465167AD",
                ToRefference = "OnlyFoods",
                Amount = -50f
            },
        };
        _transactionMock.Setup(t => t.GetAllTransaction()).Returns(list);

        // Act
        var json = _controller.GetAllTransaction();
        var result = JsonSerializer.Deserialize<List<Transaction>>(json);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(2, result!.Count);
        _transactionMock.Verify(t => t.GetAllTransaction(), Times.Once);
    }

    [TestMethod]
    public void CreateTransaction_ReturnsSerializedCreatedTransaction()
    {
        // Arrange            
        var input = new Transaction
        {
            TransactionDate = DateTimeOffset.Parse("2025-01-10T09:00:00Z"),
            TransactionType = TransactionType.Fee,
            AccountId = 1,
            FromAccountNumber = "EXT-100-ARISHA",
            FromRefference = "FEE",
            ToAccountNumber = "45451-McD",
            ToRefference = "Big Mac",
            Amount = 200f
        };
        var created = new Transaction
        {
            Id = 5,
            AccountId = input.AccountId,
            Amount = input.Amount,
            FromAccountNumber = input.FromAccountNumber,
            TransactionType = input.TransactionType,
            FromRefference = input.FromRefference,
            ToAccountNumber = input.ToAccountNumber,
            ToRefference = input.ToRefference,
            TransactionDate = input.TransactionDate
        };

        _transactionMock.Setup(t => t.CreateTransaction(input)).Returns(created);

        // Act
        var json = _controller.CreateTransaction(input);
        var result = JsonSerializer.Deserialize<Transaction>(json);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(created.Id, result!.Id);
        Assert.AreEqual(created.Amount, result.Amount);
        _transactionMock.Verify(t => t.CreateTransaction(input), Times.Once);
    }

    [TestMethod]
    public void GetTransactionsForFromAccountNumber_ReturnsSerializedList()
    {
        // Arrange
        string accountNumber = "ACC-123";
        var list = new List<Transaction>
        {
            new Transaction
            {
                Id = 1,
                TransactionDate = DateTimeOffset.UtcNow,
                TransactionType = TransactionType.Debit,
                AccountId = 10,
                FromAccountNumber = accountNumber,
                FromRefference = "Ref1",
                ToAccountNumber = "ACC-999",
                ToRefference = "RefA",
                Amount = 50f
            },
            new Transaction
            {
                Id = 2,
                TransactionDate = DateTimeOffset.UtcNow.AddMinutes(-10),
                TransactionType = TransactionType.Debit,
                AccountId = 10,
                FromAccountNumber = accountNumber,
                FromRefference = "Ref2",
                ToAccountNumber = "ACC-888",
                ToRefference = "RefB",
                Amount = 75f
            }
        };

        _transactionMock.Setup(t => t.GetTransactionsForFromAccountNumber(accountNumber)).Returns(list);

        // Act
        var json = _controller.GetTransactionsForFromAccountNumber(accountNumber);
        var result = JsonSerializer.Deserialize<List<Transaction>>(json);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(2, result!.Count);
        Assert.IsTrue(result.All(x => x.FromAccountNumber == accountNumber));
        _transactionMock.Verify(t => t.GetTransactionsForFromAccountNumber(accountNumber), Times.Once);
    }

    [TestMethod]
    public void GetTransactionsForToAccountNumber_ReturnsSerializedList()
    {
        // Arrange
        string accountNumber = "ACC-456";
        var list = new List<Transaction>
        {
            new Transaction
            {
                Id = 3,
                TransactionDate = DateTimeOffset.UtcNow,
                TransactionType = TransactionType.Credit,
                AccountId = 20,
                FromAccountNumber = "ACC-111",
                FromRefference = "Ref3",
                ToAccountNumber = accountNumber,
                ToRefference = "RefC",
                Amount = 20f
            },
            new Transaction
            {
                Id = 4,
                TransactionDate = DateTimeOffset.UtcNow.AddHours(-1),
                TransactionType = TransactionType.Credit,
                AccountId = 20,
                FromAccountNumber = "ACC-222",
                FromRefference = "Ref4",
                ToAccountNumber = accountNumber,
                ToRefference = "RefD",
                Amount = 40f
            }
        };

        _transactionMock.Setup(t => t.GetTransactionsForToAccountNumber(accountNumber)).Returns(list);

        // Act
        var json = _controller.GetTransactionsForToAccountNumber(accountNumber);
        var result = JsonSerializer.Deserialize<List<Transaction>>(json);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(2, result!.Count);
        Assert.IsTrue(result.All(x => x.ToAccountNumber == accountNumber));
        _transactionMock.Verify(t => t.GetTransactionsForToAccountNumber(accountNumber), Times.Once);
    }

}

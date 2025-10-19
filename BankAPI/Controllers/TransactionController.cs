using BankAPI.Data.Interface;
using BankAPI.Entity;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace BankAPI.Controllers;

[ApiController]
[Route("[controller]")]

public class TransactionController : Controller
{
    private readonly ILogger<TransactionController> _logger;
    private readonly ITransaction _transaction;

    /// <summary>
    /// Constructs a TransactionController.
    /// </summary>
    /// <param name="logger">Logger instance for logging events and errors.</param>
    /// <param name="transaction">Transaction service implementing ITransaction.</param>
    public TransactionController(ILogger<TransactionController> logger, ITransaction transaction)
    {
        _logger = logger;
        _transaction = transaction;
    }

    /// <summary>
    /// Retrieves transactions for a specific account by its integer Id.
    /// </summary>
    /// <param name="accountnId">The integer identifier of the account.</param>
    /// <returns>
    /// JSON serialized list of Transaction objects associated with the specified account.
    /// </returns>
    [HttpGet("gettransaction/{accountnId}", Name = "GetTransactionsByAccountId")]
    public string GetTransactionsByAccountId(int accountnId)
    {
        return JsonSerializer.Serialize(_transaction.GetTransactionsByAccountId(accountnId));
    }

    /// <summary>
    /// Retrieves all transactions.
    /// </summary>
    /// <remarks>
    /// Returns a JSON array of Transaction objects.
    /// </remarks>
    /// <returns>JSON serialized list of all transactions.</returns>
    [HttpGet("gettransactions", Name = "GetAllTransaction")]
    public string GetAllTransaction()
    {
        return JsonSerializer.Serialize(_transaction.GetAllTransaction());
    }

    /// <summary>
    /// Creates a new transaction.
    /// </summary>
    /// <remarks>
    /// The request body should contain a Transaction object with required fields populated (e.g., FromAccountNumber, ToAccountNumber, Amount).
    /// </remarks>
    /// <param name="transaction">Transaction object to create.</param>
    /// <returns>JSON serialized result of the created transaction or an error message on failure.</returns>
    [HttpPost("addtransaction", Name = "CreateTransaction")]
    public string CreateTransaction(Transaction transaction)
    {
        return JsonSerializer.Serialize(_transaction.CreateTransaction(transaction));
    }

    /// <summary>
    /// Retrieves transactions where the specified account number is the source (FromAccountNumber).
    /// </summary>
    /// <param name="accountNumber">Source account number string (e.g., "ACC12345").</param>
    /// <returns>JSON serialized list of transactions from the specified account number.</returns>
    [HttpGet("gettransactionFrom/{accountNumber}", Name = "GetTransactionsForFromAccountNumber")]
    public string GetTransactionsForFromAccountNumber(string accountNumber)
    {
        return JsonSerializer.Serialize(_transaction.GetTransactionsForFromAccountNumber(accountNumber));
    }

    /// <summary>
    /// Retrieves transactions where the specified account number is the source (FromAccountNumber).
    /// </summary>
    /// <param name="accountNumber">Source account number string (e.g., "ACC12345").</param>
    /// <returns>JSON serialized list of transactions from the specified account number.</returns>
    [HttpGet("gettransactionTo/{accountNumber}", Name = "GetTransactionsForToAccountNumber")]
    public string GetTransactionsForToAccountNumber(string accountNumber)
    {
        return JsonSerializer.Serialize(_transaction.GetTransactionsForToAccountNumber(accountNumber));
    }
}

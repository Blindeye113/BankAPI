using BankAPI.Data.Interface;
using BankAPI.Entity;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace BankAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class AccountController : Controller
{
    private readonly ILogger<AccountController> _logger;
    private readonly IAccount _account;

    /// <summary>
    /// Constructs an AccountController.
    /// </summary>
    /// <param name="logger">Logger instance for logging events and errors.</param>
    /// <param name="account">Account service implementing IAccount.</param>
    public AccountController(ILogger<AccountController> logger, IAccount account)
    {
        _logger = logger;
        _account = account;
    }

    /// <summary>
    /// Retrieves all accounts.
    /// </summary>
    /// <remarks>
    /// Returns a JSON array of Account objects.
    /// </remarks>
    /// <returns>JSON serialized list of accounts.</returns>
    [HttpGet("GetAccounts", Name = "GetAccounts")]
    public string GetAccounts()
    {
        return JsonSerializer.Serialize(_account.GetAccounts());
    }

    /// <summary>
    /// Retrieves the balance for an account by its integer Id.
    /// </summary>
    /// <param name="accountId">The integer identifier of the account.</param>
    /// <returns>JSON serialized decimal balance for the account, or null/empty if not found.</returns>
    [HttpGet("getbalanceById/{accountId}", Name = "GetAccountBalanceByAccountId")]
    public string GetAccountBalanceByAccountId(int accountId)
    {
        return JsonSerializer.Serialize(_account.GetAccountBalanceByAccountId(accountId));
    }

    /// <summary>
    /// Retrieves the balance for an account by its account number.
    /// </summary>
    /// <param name="accountNumber">The account number string (e.g., "ACC12345").</param>
    /// <returns>JSON serialized decimal balance for the account, or null/empty if not found.</returns>

    [HttpGet("getbalanceByAccountNumber/{accountNumber}", Name = "GetAccountBalanceByAccountNumber")]
    public string GetAccountBalanceByAccountNumber(string accountNumber)
    {
        return JsonSerializer.Serialize(_account.GetAccountBalanceByAccountNumber(accountNumber));
    }

    /// <summary>
    /// Creates a new account.
    /// </summary>
    /// <remarks>
    /// Business rule: the submitted account must have a starting balance greater than 499.
    /// </remarks>
    /// <param name="account">Account object to create. Required fields should be populated (e.g., AccountNumber, Balance).</param>
    /// <returns>
    /// JSON serialized success message containing the created account's account number, or an error message when validation fails.
    /// </returns>
    [HttpPost("addaccount", Name = "AddAccount")]
    public string AddAccount(Account account)
    {
        if (account is null) return JsonSerializer.Serialize("No Account Details Submitted");

        if (account.Balance <= 499) return JsonSerializer.Serialize(string.Format("Accounnt Must have a at least {0:C}", 500));

        var addedAccount = _account.CreateAccount(account);

        return JsonSerializer.Serialize(string.Format("Account with Account Number:{0} was added", addedAccount.AccountNumber));
    }

}

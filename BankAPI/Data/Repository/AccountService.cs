using BankAPI.Data.Interface;
using BankAPI.Entity;

namespace BankAPI.Data.Repository;

public class AccountService : IAccount
{
    public List<Account> accounts = new List<Account>
    {
        new Account {
            Id = 1,
            Name = "Test",
            AccountNumber = "1261465156AD",
            Balance = 600,
            Password = "Secure",
            CusrtomerId = 1
        }
    };

    public Account CreateAccount(Account account)
    {
        accounts.Add(account);

        return account;
    }

    public float GetAccountBalanceByAccountId(int accountId)
    {
        return accounts.Where(a => a.Id.Equals(accountId)).Select(a => a.Balance).FirstOrDefault();
    }

    public float GetAccountBalanceByAccountNumber(string accountNumber)
    {
        return accounts.Where(a => a.AccountNumber.Equals(accountNumber)).Select(a => a.Balance).FirstOrDefault();
    }

    public List<Account> GetAccounts()
    {
        return accounts;
    }
}

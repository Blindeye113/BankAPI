using BankAPI.Entity;

namespace BankAPI.Data.Interface;

public interface IAccount
{
    public Account CreateAccount(Account account);
    public List<Account> GetAccounts();
    public float GetAccountBalanceByAccountId(int accountId);
    public float GetAccountBalanceByAccountNumber(string accountNumber);
}

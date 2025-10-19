using BankAPI.Entity;

namespace BankAPI.Data.Interface;

public interface ITransaction
{
    public List<Transaction> GetAllTransaction();
    public List<Transaction> GetTransactionsByAccountId(int accountId);
    public List<Transaction> GetTransactionsForFromAccountNumber(string accountNumber);
    public List<Transaction> GetTransactionsForToAccountNumber(string accountNumber);
    public Transaction CreateTransaction(Transaction transaction);
}

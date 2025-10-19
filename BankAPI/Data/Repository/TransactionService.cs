using BankAPI.Data.Interface;
using BankAPI.Entity;
using BankAPI.Enum;

namespace BankAPI.Data.Repository;

public class TransactionService : ITransaction
{
    public List<Transaction> transactions = new List<Transaction>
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

    public Transaction CreateTransaction(Transaction transaction)
    {
        transaction.Id = transactions.Max(c => c.Id) + 1;
        transactions.Add(transaction);
        return transaction;
    }

    public List<Transaction> GetAllTransaction()
    {
        return transactions;
    }

    public List<Transaction> GetTransactionsByAccountId(int accountId)
    {
        return transactions.Where(t => t.AccountId.Equals(accountId)).OrderBy(t => t.TransactionDate).ToList();
    }

    public List<Transaction> GetTransactionsForFromAccountNumber(string accountNumber)
    {
        return transactions.Where(t => t.FromAccountNumber.Equals(accountNumber)).OrderBy(t => t.TransactionDate).ToList();
    }
    public List<Transaction> GetTransactionsForToAccountNumber(string accountNumber)
    {
        return transactions.Where(t => t.ToAccountNumber.Equals(accountNumber)).OrderBy(t => t.TransactionDate).ToList();
    }
}

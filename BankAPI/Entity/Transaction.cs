using BankAPI.Enum;

namespace BankAPI.Entity;

public class Transaction
{
    public int Id { get; set; }
    public required DateTimeOffset TransactionDate { get; set; }
    public required TransactionType TransactionType  { get; set; }
    public required int AccountId { get; set; }
    public required string FromAccountNumber { get; set; }
    public required string FromRefference { get; set; }
    public required string ToAccountNumber { get; set; }
    public required string ToRefference { get; set; }
    public required float Amount { get; set; }

}

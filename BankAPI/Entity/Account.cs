namespace BankAPI.Entity;

public class Account
{
    public int Id {  get; set; }
    public required string Name { get; set; }
    public required string AccountNumber { get; set; }
    public required string Password { get; set; }
    public required int CusrtomerId {  get; set; }
    public required float Balance { get; set; }

    public List<Transaction>? Transactions { get; set; }
}

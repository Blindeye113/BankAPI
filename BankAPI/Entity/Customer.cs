namespace BankAPI.Entity;

public class Customer
{
    public int Id { get; set; }
    public required string Name { get; set; }

    public virtual List<Account>? Accounts { get; set; }
}

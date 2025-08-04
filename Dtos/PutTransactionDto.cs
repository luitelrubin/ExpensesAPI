namespace Expenses.API;

public class PutTransactionDto
{
    public string Type { get; set; }
    public decimal Amount { get; set; }
    public string Category { get; set; }
}

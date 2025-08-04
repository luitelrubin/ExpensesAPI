namespace Expenses.API;

public class PostTransactionDto
{
    public string Type { get; set; }
    public decimal Amount { get; set; }
    public string Category { get; set; }
}



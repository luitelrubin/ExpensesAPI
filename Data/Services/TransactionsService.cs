using Expenses.API.Data;
using Expenses.API.Models;
namespace Expenses.API.Data.Services;

public interface ITransactionService
{
    Transaction Create(PostTransactionDto tx);
    List<Transaction>? RetrieveAll();
    Transaction? RetrieveById(int id);
    Transaction? Update(int id, PutTransactionDto tx);
    void Delete(int id);
}
public class TransactionsService(AppDbContext context) : ITransactionService
{
    public Transaction Create(PostTransactionDto payLoad)
    {
        var newTransaction = new Transaction()
        {
            Type = payLoad.Type,
            Amount = payLoad.Amount,
            Category = payLoad.Category,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        context.Transactions.Add(newTransaction);
        context.SaveChanges();
        return newTransaction;
    }
    public List<Transaction>? RetrieveAll()
    {
        var transactionList = context.Transactions.ToList();
        return transactionList;
    }

    public Transaction? RetrieveById(int id)
    {
        var transaction = context.Transactions.SingleOrDefault((n) => n.Id == id);
        return transaction;
    }

    public Transaction? Update(int id, PutTransactionDto payLoad)
    {
        var transaction = context.Transactions.SingleOrDefault((tx) => tx.Id == id);
        if (transaction != null)
        {
            transaction.Type = payLoad.Type;
            transaction.Amount = payLoad.Amount;
            transaction.Category = payLoad.Category;
            transaction.UpdatedAt = DateTime.UtcNow;


            context.Transactions.Update(transaction);
            context.SaveChanges();
        }
        return transaction;
    }
    public void Delete(int id)
    {
        var transaction = context.Transactions.SingleOrDefault((tx) => tx.Id == id);
        if (transaction != null)
        {
            context.Transactions.Remove(transaction);
            context.SaveChanges();
        }
    }
}

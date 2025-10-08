using MonopolySobes.App.Queries;
using MonopolySobes.Domain;

namespace MonopolySobes.Test.QueryTests;

public class GetMonthAmoutTests
{
    [Fact]
    public void GetMonthAmount_empty_Correct()
    {
        var wallet = Wallet.Create("Test Wallet", 100, Currency.RUS);

        List<Transaction> transactions =
        [
            Transaction.Create(new DateTime(2025, 1, 1), TransactionType.Income, 10, "some description"),
            Transaction.Create(new DateTime(2025, 1, 2), TransactionType.Income, 10, "some description"),
            Transaction.Create(new DateTime(2025, 1, 3), TransactionType.Expense, 10, "some description"),
            Transaction.Create(new DateTime(2025, 1, 4), TransactionType.Expense, 10, "some description"),
            Transaction.Create(new DateTime(2025, 1, 10, 10, 10, 1), TransactionType.Income, 10, "some description"),
            Transaction.Create(new DateTime(2025, 1, 10, 10, 10, 1), TransactionType.Income, 10, "some description"),
            Transaction.Create(new DateTime(2025, 1, 10, 10, 10, 2), TransactionType.Income, 10, "some description"),
            Transaction.Create(new DateTime(2025, 1, 31, 23, 59, 59), TransactionType.Income, 10, "some description"),
        ];
        
        foreach (var transaction in transactions)
            wallet.AddTransaction(transaction);

        var handler = new GetMonthAmountHandler();
        var query = new GetMonthAmountQuery(wallet, 2025, 1);
        var result = handler.Handle(query);
        
        Assert.Equal(40, result.Amount);
    }
    
    [Fact]
    public void GetMonthAmount_full_Correct()
    {
        var wallet = Wallet.Create("Test Wallet", 100, Currency.RUS);

        List<Transaction> transactions =
        [
            Transaction.Create(new DateTime(2025, 1, 1), TransactionType.Income, 10, "some description"),
            Transaction.Create(new DateTime(2025, 1, 2), TransactionType.Income, 10, "some description"),
            Transaction.Create(new DateTime(2025, 1, 3), TransactionType.Income, 10, "some description"),
            Transaction.Create(new DateTime(2025, 1, 4), TransactionType.Income, 10, "some description"),
            Transaction.Create(new DateTime(2025, 1, 10, 10, 10, 1), TransactionType.Income, 10, "some description"),
            Transaction.Create(new DateTime(2025, 1, 10, 10, 10, 1), TransactionType.Income, 10, "some description"),
            Transaction.Create(new DateTime(2025, 1, 10, 10, 10, 2), TransactionType.Income, 10, "some description"),
            Transaction.Create(new DateTime(2025, 1, 31, 23, 59, 59), TransactionType.Income, 10, "some description"),
            Transaction.Create(new DateTime(2025, 2, 1), TransactionType.Expense, 10, "some description"),
            Transaction.Create(new DateTime(2025, 2, 2), TransactionType.Expense, 10, "some description"),
            Transaction.Create(new DateTime(2025, 2, 3), TransactionType.Expense, 10, "some description"),
            Transaction.Create(new DateTime(2025, 2, 4), TransactionType.Expense, 10, "some description"),
            Transaction.Create(new DateTime(2025, 2, 10, 10, 10, 1), TransactionType.Expense, 10, "some description"),
            Transaction.Create(new DateTime(2025, 2, 10, 10, 10, 1), TransactionType.Expense, 10, "some description"),
            Transaction.Create(new DateTime(2025, 2, 10, 10, 10, 2), TransactionType.Expense, 10, "some description"),
            Transaction.Create(new DateTime(2025, 2, 28, 23, 59, 59), TransactionType.Income, 10, "some description"),
            Transaction.Create(new DateTime(2025, 3, 1), TransactionType.Income, 10, "some description"),
            Transaction.Create(new DateTime(2025, 3, 2), TransactionType.Income, 10, "some description"),
            Transaction.Create(new DateTime(2025, 3, 3), TransactionType.Expense, 10, "some description"),
            Transaction.Create(new DateTime(2025, 3, 4), TransactionType.Expense, 10, "some description"),
            Transaction.Create(new DateTime(2025, 3, 10, 10, 10, 1), TransactionType.Income, 10, "some description"),
            Transaction.Create(new DateTime(2025, 3, 10, 10, 10, 1), TransactionType.Income, 10, "some description"),
            Transaction.Create(new DateTime(2025, 3, 10, 10, 10, 2), TransactionType.Income, 10, "some description"),
            Transaction.Create(new DateTime(2025, 3, 31, 23, 59, 59), TransactionType.Income, 10, "some description"),
        ];
        
        foreach (var transaction in transactions)
            wallet.AddTransaction(transaction);

        var handler = new GetMonthAmountHandler();
        var query = new GetMonthAmountQuery(wallet, 2025, 2);
        var result = handler.Handle(query);
        
        Assert.Equal(-60, result.Amount);
    }
    
}
using MonopolySobes.Domain;

namespace MonopolySobes.Test.DomainTests;

public class WalletTests
{
    [Theory]
    [InlineData(10, TransactionType.Income, 5, 15)]
    [InlineData(0, TransactionType.Income, 10, 10)]
    [InlineData(20, TransactionType.Expense, 5, 15)]
    [InlineData(10, TransactionType.Expense, 10, 0)]
    public void AddTransaction_1transaction_CorrectAmount(
        int startAmount,
        TransactionType transactionType,
        int transactionAmount,
        int expectedAmount)
    {
        var wallet = Wallet.Create("Test wallet", startAmount, Currency.RUS);
        var transaction = Transaction.Create(DateTime.Now, transactionType, transactionAmount, "some description");
        wallet.AddTransaction(transaction);
        Assert.Equal(expectedAmount, wallet.CurrentBalance);
    }

    [Theory]
    [InlineData(10, TransactionType.Income, 5)]
    [InlineData(0, TransactionType.Income, 10)]
    [InlineData(20, TransactionType.Expense, 5)]
    [InlineData(10, TransactionType.Expense, 10)]
    public void AddTransaction_1transaction_CorrectList(
        int startAmount,
        TransactionType transactionType,
        int transactionAmount)
    {
        var wallet = Wallet.Create("Test wallet", startAmount, Currency.RUS);
        var transaction = Transaction.Create(DateTime.Now, transactionType, transactionAmount, "some description");
        wallet.AddTransaction(transaction);
        Assert.Equal([transaction], wallet.Transactions);
    }

    [Theory]
    [InlineData(0, TransactionType.Expense, 5)]
    [InlineData(10, TransactionType.Expense, 11)]
    public void AddTransaction_1transaction_TooLowBalance(
        int startAmount,
        TransactionType transactionType,
        int transactionAmount)
    {
        var wallet = Wallet.Create("Test wallet", startAmount, Currency.RUS);
        var transaction = Transaction.Create(DateTime.Now, transactionType, transactionAmount, "some description");
        Assert.Throws<InvalidOperationException>(() => wallet.AddTransaction(transaction));
    }

    [Theory]
    [InlineData(0, TransactionType.Income, 0)]
    [InlineData(0, TransactionType.Income, -5)]
    [InlineData(10, TransactionType.Expense, 0)]
    [InlineData(10, TransactionType.Expense, -5)]
    public void AddTransaction_1transaction_InvalidTransaction(
        int startAmount,
        TransactionType transactionType,
        int transactionAmount)
    {
        Assert.Throws<ArgumentException>(() =>
            Transaction.Create(DateTime.Now, transactionType, transactionAmount, "some description"));
    }

    [Theory]
    [InlineData(10, TransactionType.Income, 5, TransactionType.Income, 5, 20)]
    [InlineData(10, TransactionType.Income, 15, TransactionType.Expense, 5, 20)]
    [InlineData(10, TransactionType.Expense, 5, TransactionType.Income, 10, 15)]
    [InlineData(10, TransactionType.Expense, 6, TransactionType.Expense, 4, 0)]
    public void AddTransaction_2transactions_CorrectAmount(
        int startAmount,
        TransactionType firstTransactionType,
        int firstTransactionAmount,
        TransactionType secondTransactionType,
        int secondTransactionAmount,
        int expectedAmount)
    {
        var wallet = Wallet.Create("Test wallet", startAmount, Currency.RUS);
        var firstTransaction = Transaction.Create(
            DateTime.Now,
            firstTransactionType,
            firstTransactionAmount,
            "some description"
        );
        var secondTransaction = Transaction.Create(
            DateTime.Now.AddSeconds(1),
            secondTransactionType,
            secondTransactionAmount,
            "some description 2"
        );
        wallet.AddTransaction(firstTransaction);
        wallet.AddTransaction(secondTransaction);
        Assert.Equal(expectedAmount, wallet.CurrentBalance);
    }
    
    [Theory]
    [InlineData(10, TransactionType.Income, 5, TransactionType.Income, 5)]
    [InlineData(10, TransactionType.Income, 15, TransactionType.Expense, 5)]
    [InlineData(10, TransactionType.Expense, 5, TransactionType.Income, 10)]
    [InlineData(10, TransactionType.Expense, 6, TransactionType.Expense, 4)]
    public void AddTransaction_2transactions_CorrectList(
        int startAmount,
        TransactionType firstTransactionType,
        int firstTransactionAmount,
        TransactionType secondTransactionType,
        int secondTransactionAmount)
    {
        var wallet = Wallet.Create("Test wallet", startAmount, Currency.RUS);
        var firstTransaction = Transaction.Create(
            DateTime.Now,
            firstTransactionType,
            firstTransactionAmount,
            "some description"
        );
        var secondTransaction = Transaction.Create(
            DateTime.Now.AddSeconds(1),
            secondTransactionType,
            secondTransactionAmount,
            "some description 2"
        );
        wallet.AddTransaction(firstTransaction);
        wallet.AddTransaction(secondTransaction);
        Assert.Equal([firstTransaction, secondTransaction], wallet.Transactions);
    }
}
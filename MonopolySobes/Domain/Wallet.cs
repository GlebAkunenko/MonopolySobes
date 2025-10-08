namespace MonopolySobes.Domain;

public class Wallet
{
    protected List<Transaction> _transactions;

    public Guid Id { get; protected set; }
    public string Name { get; protected set; }
    public int CurrentBalance { get; protected set; }
    public Currency Currency { get; protected set; }
    public IReadOnlyCollection<Transaction> Transactions => _transactions.AsReadOnly();

    protected Wallet()
    {
    }

    public static Wallet Create(string name, int initialBalance, Currency currency)
    {
        return new Wallet
        {
            Id = Guid.NewGuid(),
            Name = name,
            CurrentBalance = initialBalance,
            Currency = currency,
            _transactions = new List<Transaction>()
        };
    }

    public void AddTransaction(Transaction transaction)
    {
        switch (transaction.Type)
        {
            case TransactionType.Income:
                CurrentBalance += transaction.Amount;
                break;
            case TransactionType.Expense:
                if (CurrentBalance < transaction.Amount)
                    throw new InvalidOperationException("The current balance is too low");

                CurrentBalance -= transaction.Amount;
                break;
            default:
                throw new ArgumentOutOfRangeException($"Invalid transaction type: {transaction.Type}");
        }

        _transactions.Add(transaction);
    }
}

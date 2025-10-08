namespace MonopolySobes.Domain;

public class Transaction
{
    public Guid Id { get; protected set; }
    public DateTime DateTime { get; protected set; }
    public int Amount { get; protected set; }
    public string Description { get; protected set; }
    public TransactionType Type { get; protected set; }

    public int Effect => Type switch
    {
        TransactionType.Income => Amount,
        TransactionType.Expense => -Amount,
    };

    protected Transaction()
    {
    }

    public static Transaction Create(DateTime dateTime, TransactionType type, int amount, string description)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than 0");

        return new Transaction
        {
            Id = Guid.NewGuid(),
            Type = type,
            DateTime = dateTime,
            Amount = amount,
            Description = description,
        };
    }
}

public enum TransactionType
{
    Income = 1,
    Expense = 2,
}

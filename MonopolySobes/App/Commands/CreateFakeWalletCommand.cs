namespace MonopolySobes.App.Commands;

public class CreateFakeWalletCommand(int transactionCount)
{
    public int TransactionCount { get; } = transactionCount;
}

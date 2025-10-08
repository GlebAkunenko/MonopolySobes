using MonopolySobes.Domain;

namespace MonopolySobes.App.Commands;

public class CreateFakeWalletHandler
{
    public Wallet Handle(CreateFakeWalletCommand command)
    {
        var random = new Random();
        var result = Wallet.Create($"Wallet-{random.Next(100, 1000)}", 0, Currency.RUS);

        for (int i = 0; i < command.TransactionCount; i++)
        {
            int typeNumber = random.Next(1, 2 + 1); // === 1 or 2
            var type = (TransactionType)typeNumber;

            int amount;
            if (type == TransactionType.Income)
                amount = random.Next(100, 1000);
            else if (result.CurrentBalance < 100)
            {
                // Here we try again
                i--;
                continue;
            }
            else
                amount = random.Next(100, Math.Min(result.CurrentBalance, 1000));

            var transaction = Transaction.Create(
                dateTime: DateTime.Now.AddDays(i).AddMinutes(amount),
                type: type,
                amount: amount,
                description: $"Transaction {i}"
            );
            result.AddTransaction(transaction);
        }

        return result;
    }
}

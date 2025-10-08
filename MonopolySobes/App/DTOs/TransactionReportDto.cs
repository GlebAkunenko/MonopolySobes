using MonopolySobes.Domain;

namespace MonopolySobes.App.DTOs;

public class TransactionReportDto
{
    public DateTime DateTime { get; }
    public TransactionType TransactionType { get; }
    public int Amount { get; }

    public TransactionReportDto(Transaction model)
    {
        DateTime = model.DateTime;
        TransactionType = model.Type;
        Amount = model.Amount;
    }
}

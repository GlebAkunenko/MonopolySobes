using MonopolySobes.Domain;

namespace MonopolySobes.App.DTOs;

public class TransactionReportDto
{
    public DateTime DateTime { get; set; }
    public TransactionType TransactionType { get; set; }
    public int Amount { get; set; }

    public TransactionReportDto(Transaction model)
    {
        DateTime = model.DateTime;
        TransactionType = model.Type;
        Amount = model.Amount;
    }
}

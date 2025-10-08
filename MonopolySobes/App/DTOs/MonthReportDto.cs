using MonopolySobes.App.Queries;

namespace MonopolySobes.App.DTOs;

public class MonthReportDto
{
    public required MakeMonthReportQuery Query { get; init; }
    public required List<TransactionReportDto> Transactions { get; init; }
}

using MonopolySobes.App.Queries;

namespace MonopolySobes.App.DTOs;

public class MonthReportDto
{
    public required MakeMonthReportQuery Query { get; set; }
    public required List<TransactionReportDto> Transactions { get; set; }
}

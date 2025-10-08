using MonopolySobes.App.Queries;

namespace MonopolySobes.App.DTOs;

public class TopExpenseReportDto
{
    public required TopExpenseReportQuery Query { get; init; }
    public required List<TopExpenseWalletReportDto> Wallets { get; init; }
}

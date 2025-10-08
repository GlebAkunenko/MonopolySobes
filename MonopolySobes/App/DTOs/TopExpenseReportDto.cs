using MonopolySobes.App.Queries;

namespace MonopolySobes.App.DTOs;

public class TopExpenseReportDto
{
    public required TopExpenseReportQuery Query { get; set; }
    public required List<TopExpenseWalletReportDto> Wallets { get; set; }
}

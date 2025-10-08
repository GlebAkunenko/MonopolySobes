namespace MonopolySobes.App.DTOs;

public class TopExpenseWalletReportDto
{
    public required string WalletName { get; init; }
    public required List<TransactionReportDto> Transactions { get; init; }
}

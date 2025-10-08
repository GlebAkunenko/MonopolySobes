namespace MonopolySobes.App.DTOs;

public class TopExpenseWalletReportDto
{
    public required string WalletName { get; set; }
    public required List<TransactionReportDto> Transactions { get; set; }
}

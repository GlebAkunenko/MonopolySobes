using MonopolySobes.App.DTOs;
using MonopolySobes.Domain;

namespace MonopolySobes.App.Queries;

public class TopExpenseReportHandler
{
    private TopExpenseWalletReportDto GetWalletReport(Wallet wallet, TopExpenseReportQuery query)
    {
        var transactions = wallet.Transactions;

        var targetTransactionsQuery =
            from t in transactions
            where t.Type == TransactionType.Expense &&
                  query.FromDate <= t.DateTime && t.DateTime <= query.ToDate
            orderby t.Amount descending
            select new TransactionReportDto(t);

        var targetTransactions = targetTransactionsQuery.Take(query.ReportLength).ToList();

        return new TopExpenseWalletReportDto { Transactions = targetTransactions, WalletName = wallet.Name, };
    }

    public TopExpenseReportDto Handle(TopExpenseReportQuery query)
    {
        var walletReports = new List<TopExpenseWalletReportDto>();
        foreach (var wallet in query.Wallets)
            walletReports.Add(GetWalletReport(wallet, query));
        return new TopExpenseReportDto { Query = query, Wallets = walletReports };
    }
}

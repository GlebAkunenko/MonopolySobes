using MonopolySobes.Domain;

namespace MonopolySobes.App.Queries;

public class TopExpenseReportQuery
{
    public List<Wallet> Wallets { get; set; }
    public int ReportLength { get; init; }
    public DateTime FromDate { get; init; }
    public DateTime ToDate { get; init; }

    public TopExpenseReportQuery(List<Wallet> wallets, int reportLength, int month)
        : this(wallets, reportLength, DateTime.Now.Year, month)
    {
    }

    public TopExpenseReportQuery(List<Wallet> wallets, int reportLength, int year, int month)
    {
        Wallets = wallets;
        ReportLength = reportLength;
        FromDate = new DateTime(year, month, 1);
        ToDate = FromDate.AddMonths(1).AddDays(-1);
    }
}

using MonopolySobes.Domain;

namespace MonopolySobes.App.Queries;

public class MakeMonthReportQuery
{
    public Wallet TargetWallet { get; init; }
    public DateTime FromDate { get; init; }
    public DateTime ToDate { get; init; }

    public MakeMonthReportQuery(Wallet targetWallet, int month)
        : this(targetWallet, DateTime.Now.Year, month)
    {
    }

    public MakeMonthReportQuery(Wallet targetWallet, int year, int month)
    {
        TargetWallet = targetWallet;
        FromDate = new DateTime(year, month, 1);
        ToDate = FromDate.AddMonths(1).AddDays(-1);
    }
}

using MonopolySobes.App.DTOs;
using MonopolySobes.Domain;

namespace MonopolySobes.App.Queries;

public class MakeMonthReportHandler
{
    public MonthReportDto Handle(MakeMonthReportQuery query)
    {
        var transactions = query.TargetWallet.Transactions;
        var incomeTransactionsQuery =
            from t in transactions
            where t.Type == TransactionType.Income &&
                  query.FromDate <= t.DateTime && t.DateTime <= query.ToDate
            orderby t.DateTime descending
            select t;

        var expenseTransactionsQuery =
            from t in transactions
            where t.Type == TransactionType.Expense &&
                  query.FromDate <= t.DateTime && t.DateTime <= query.ToDate
            orderby t.DateTime descending
            select t;

        var incomeTransactions = incomeTransactionsQuery.ToList();
        var expenseTransactions = expenseTransactionsQuery.ToList();
        var allTransactions = new List<List<Transaction>>();
        allTransactions.Add(incomeTransactions);
        allTransactions.Add(expenseTransactions);
        allTransactions.Sort((group1, group2) => -group1.Sum(t => t.Amount).CompareTo(group2.Sum(t => t.Amount)));

        var result = new List<Transaction>();
        result.AddRange(allTransactions[0]);
        result.AddRange(allTransactions[1]);

        return new MonthReportDto
        {
            Query = query, Transactions = result.Select(t => new TransactionReportDto(t)).ToList()
        };
    }
}

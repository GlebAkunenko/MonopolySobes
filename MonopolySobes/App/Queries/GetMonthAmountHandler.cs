using MonopolySobes.App.DTOs;

namespace MonopolySobes.App.Queries;

public class GetMonthAmountHandler
{
    public MonthAmountDto Handle(GetMonthAmountQuery query)
    {
        var transactionQuery =
            from t in query.TargetWallet.Transactions
            where query.FromDate <= t.DateTime && t.DateTime <= query.ToDate
            select t;

        int result = transactionQuery.Sum(t => t.Effect);
        return new MonthAmountDto { Query = query, Amount = result };
    }
}

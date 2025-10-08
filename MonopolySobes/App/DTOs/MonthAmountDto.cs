using MonopolySobes.App.Queries;

namespace MonopolySobes.App.DTOs;

public class MonthAmountDto
{
    public required GetMonthAmountQuery Query { get; init; }
    public required int Amount { get; init; }
}

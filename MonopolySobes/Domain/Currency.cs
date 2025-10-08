public class Currency : IEquatable<Currency>
{
    public string Code { get; }
    public string Symbol { get; }
    public string Name { get; }

    private Currency(string code, string symbol, string name)
    {
        Code = code;
        Symbol = symbol;
        Name = name;
    }

    public static readonly Currency RUS = new("RUS", "\u20bd", "Ruble");

    public bool Equals(Currency? other)
        => other is not null && Code == other.Code;

    public override bool Equals(object? obj) => Equals(obj as Currency);
    public override int GetHashCode() => Code.GetHashCode();
}

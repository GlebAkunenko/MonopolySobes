using MonopolySobes.App.DTOs;
using MonopolySobes.Domain;

namespace MonopolySobes;

public class Printer
{
    private string GetMonthName(int month) => month switch
    {
        1 => "January",
        2 => "February",
        3 => "March",
        4 => "April",
        5 => "May",
        6 => "June",
        7 => "July",
        8 => "August",
        9 => "September",
        10 => "October",
        11 => "November",
        12 => "December",
        _ => throw new ArgumentOutOfRangeException(nameof(month), month, null)
    };


    private void PrintTransaction(TransactionReportDto transaction)
    {
        Console.Write(transaction.DateTime.ToString("dd.MM.yyyy HH:mm:ss"));
        Console.Write("\t");
        if (transaction.TransactionType == TransactionType.Income)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write($"+{transaction.Amount}");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write($"-{transaction.Amount}");
        }

        Console.ResetColor();
        Console.Write("\n");
    }

    private void PrintWallet(TopExpenseWalletReportDto wallet, TopExpenseReportDto report)
    {
        Console.WriteLine(
            $"Top {report.Query.ReportLength} the most big expense transactions for {wallet.WalletName} on {GetMonthName(report.Query.FromDate.Month)}");
        Console.WriteLine("\tDate\t\tAmount");
        foreach (var transaction in wallet.Transactions)
            PrintTransaction(transaction);
        Console.WriteLine();
    }

    public void PrintMonthReport(MonthReportDto report)
    {
        Console.WriteLine($"All transaction on {GetMonthName(report.Query.FromDate.Month)}");
        Console.WriteLine("\tDate\t\tAmount");
        foreach (var transaction in report.Transactions)
            PrintTransaction(transaction);
    }

    public void PrintTopReport(TopExpenseReportDto report)
    {
        foreach (var wallet in report.Wallets)
            PrintWallet(wallet, report);
    }
}

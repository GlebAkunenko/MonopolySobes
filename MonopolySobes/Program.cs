using MonopolySobes;
using MonopolySobes.App.Commands;
using MonopolySobes.App.Queries;
using MonopolySobes.Domain;

var handler = new CreateFakeWalletHandler();
var initQuery = new CreateFakeWalletCommand(transactionCount: 100);
var wallet = handler.Handle(initQuery);

var mouthQuery = new MakeMonthReportQuery(wallet, DateTime.Now.Month);
var monthReportHandler = new MakeMonthReportHandler();
var monthReport = monthReportHandler.Handle(mouthQuery);


var wallets = new List<Wallet>();

wallets.Add(wallet);
for (int i = 1; i < 5; i++)
{
    initQuery = new CreateFakeWalletCommand(transactionCount: 100);
    wallet = handler.Handle(initQuery);
    wallets.Add(wallet);
}

var topExpenseQuery = new TopExpenseReportQuery(wallets, 3, DateTime.Now.Month);
var topExpenseReportHandler = new TopExpenseReportHandler();
var topExpenseReport = topExpenseReportHandler.Handle(topExpenseQuery);

var printer = new Printer();

Console.WriteLine();
printer.PrintMonthReport(monthReport);
Console.WriteLine();
printer.PrintTopReport(topExpenseReport);
Console.WriteLine();


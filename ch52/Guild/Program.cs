// Listing 52.11: who has paid the yearly fee?
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var archive = new Archive();
decimal total = 0;
foreach (union member in archive.Active())
{
    decimal fee = (decimal)member.Fee;
    bool settled = archive.Paid(member.Id) == fee;
    total += fee;
    Console.WriteLine($"{member.Name,-8} {fee,6:0.00}  {(settled ? "paid" : "REMINDER")}");
}
Console.WriteLine($"total    {total,6:0.00}");
Console.WriteLine($"{archive.Get(4).Name}: {archive.Closure(4)?.Reason}");

// Listing 52.16: who has paid the yearly fee? The version for C# 15
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var archive = new Archive();
foreach (Guild guild in archive.Guilds)
{
    Console.WriteLine($"{guild.Name,-8} {guild.Fee,6:0.00}  {Describe(archive.StandingOf(guild))}");
}

static string Describe(Standing standing) => standing switch
{
    Settled => "paid",
    Owes(var amount) => $"REMINDER: {amount:0.00} are missing",
    Gone(var reason) => $"has left: {reason}",
};

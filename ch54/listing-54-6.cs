// Listing 54.6: the same class, and the real service on the internet
#:project Lectern/src/Lectern.Core
#:project Lectern/src/Lectern.Services
using System.Text;
using Lectern;
using Lectern.Services;

Console.OutputEncoding = Encoding.UTF8;
using var network = new SocketsHttpHandler();
var source = OpenLibrary.Create(network, TimeProvider.System, new Uri("https://openlibrary.org/"), distance: TimeSpan.FromSeconds(1));
foreach (string number in (string[])["9780441013593", "9780141439587", "9789919999926"])
{
    Lookup answer = await source.FindAsync((Ean)Ean.Parse(number).Value!, CancellationToken.None);
    Console.WriteLine($"{number}: {answer.Value}");
}

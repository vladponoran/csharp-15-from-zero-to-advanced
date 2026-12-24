// Listing 39.4: a struct is written in several steps, and a reader can come in between
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Offer[] offers = [new("Dune", 12.50m), new("Emma", 9.99m)];
Offer current = offers[0];
bool stop = false;

Task writer = Task.Run(() =>
{
    for (int i = 0; !Volatile.Read(ref stop); i++)
    {
        current = offers[i % 2];                               // only these two values are ever written
    }
});

var strange = new HashSet<Offer>();
for (int i = 0; i < 3_000_000; i++)
{
    Offer seen = current;
    if (seen != offers[0] && seen != offers[1])
    {
        strange.Add(seen);
    }
}
Volatile.Write(ref stop, true);
await writer;

foreach (Offer offer in offers)
{
    Console.WriteLine($"written: {offer.Title} for {offer.Price}");
}
foreach (Offer offer in strange.OrderBy(o => o.Title))
{
    Console.WriteLine($"seen:    {offer.Title} for {offer.Price}");
}

readonly record struct Offer(string Title, decimal Price);

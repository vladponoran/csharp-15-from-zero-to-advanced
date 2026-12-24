#:package Microsoft.Extensions.DependencyInjection@11.0.1
// Listing 50.20: what the container closes, and when
using Microsoft.Extensions.DependencyInjection;

var ours = new Printer("created by us");
var services = new ServiceCollection();
services.AddSingleton(ours);                                       // an existing object
services.AddKeyedSingleton("made", (_, _) => new Printer("created by the container"));
services.AddTransient<Page>();

ServiceProvider provider = services.BuildServiceProvider();
provider.GetRequiredService<Printer>();
provider.GetRequiredKeyedService<Printer>("made");
for (int i = 0; i < 1000; i++)
{
    provider.GetRequiredService<Page>().Dispose();                 // closed at once, but not forgotten
}
Console.WriteLine($"after the loop, closed {Page.Closed} times");
provider.Dispose();
Console.WriteLine($"after the container, closed {Page.Closed} times");
ours.Dispose();

public sealed class Printer(string name) : IDisposable
{
    public void Dispose() => Console.WriteLine($"closed: {name}");
}

public sealed class Page : IDisposable
{
    public static int Closed { get; private set; }
    public void Dispose() => Closed++;
}

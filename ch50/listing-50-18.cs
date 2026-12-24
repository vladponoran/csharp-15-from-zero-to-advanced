#:package Microsoft.Extensions.DependencyInjection@11.0.1
// Listing 50.18: mistakes in the recipes, and when they are noticed
using Microsoft.Extensions.DependencyInjection;

Try("a missing recipe", services => services.AddTransient<Report>());
Try("a circle", services => services.AddTransient<Chicken>().AddTransient<Egg>());
Try("a singleton that keeps a scoped object", services => services.AddSingleton<Report>().AddScoped<IPrinter, Printer>());

void Try(string title, Action<IServiceCollection> register)
{
    Console.WriteLine($"{title}:");
    foreach (bool validate in (bool[])[false, true])
    {
        var services = new ServiceCollection();
        register(services);
        string stage = "BuildServiceProvider";
        try
        {
            using ServiceProvider provider = services.BuildServiceProvider(
                new ServiceProviderOptions { ValidateOnBuild = validate, ValidateScopes = validate });
            stage = "GetService";
            provider.GetRequiredService(services[0].ServiceType);
            Console.WriteLine($"  validation {(validate ? "on" : "off")}: nobody complains");
        }
        catch (Exception e)
        {
            Exception reason = e is AggregateException { InnerException: InvalidOperationException { InnerException: var inner } } ? inner! : e;
            Console.WriteLine($"  validation {(validate ? "on" : "off")}, in {stage}: {reason.Message.ReplaceLineEndings(" ")}");
        }
    }
}

public interface IPrinter;
public sealed class Printer : IPrinter;
public sealed class Report(IPrinter printer)
{
    public IPrinter Printer => printer;
}
public sealed class Chicken(Egg egg)
{
    public Egg Egg => egg;
}
public sealed class Egg(Chicken chicken)
{
    public Chicken Chicken => chicken;
}

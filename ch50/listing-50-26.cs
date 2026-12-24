#:package Microsoft.Extensions.DependencyInjection@11.0.1
#:package Microsoft.Extensions.Configuration.Json@11.0.1
#:package Microsoft.Extensions.Options.ConfigurationExtensions@11.0.1
// Listing 50.26: a setting that changes while the program runs
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

string folder = Path.GetFullPath("live-settings"), path = Path.Combine(folder, "appsettings.json");
Directory.CreateDirectory(folder);
Write(21);

IConfigurationRoot configuration = new ConfigurationBuilder().AddJsonFile(path, optional: false, reloadOnChange: true).Build();
var services = new ServiceCollection();
services.Configure<DeskSettings>(configuration.GetSection("Desk"));
await using (ServiceProvider provider = services.BuildServiceProvider(validateScopes: true))
{
    var monitor = provider.GetRequiredService<IOptionsMonitor<DeskSettings>>();
    var changed = new TaskCompletionSource();
    using IDisposable? listening = monitor.OnChange(_ => changed.TrySetResult());

    using IServiceScope before = provider.CreateScope();
    Show("at the start      ", before);
    Write(14);
    await changed.Task.WaitAsync(TimeSpan.FromSeconds(10));
    Show("after the change  ", before);
    using IServiceScope after = provider.CreateScope();
    Show("in another scope  ", after);

    void Show(string moment, IServiceScope scope)
    {
        int fixedValue = provider.GetRequiredService<IOptions<DeskSettings>>().Value.LoanDays;
        int perScope = scope.ServiceProvider.GetRequiredService<IOptionsSnapshot<DeskSettings>>().Value.LoanDays;
        Console.WriteLine($"{moment} IOptions {fixedValue}, IOptionsSnapshot {perScope}, IOptionsMonitor {monitor.CurrentValue.LoanDays}");
    }
}
((IDisposable)configuration).Dispose();                                       // stops watching the file
Directory.Delete(folder, recursive: true);

void Write(int days) => File.WriteAllText(path, $$"""{ "Desk": { "LoanDays": {{days}} } }""");

public sealed class DeskSettings
{
    public int LoanDays { get; set; } = 21;
}

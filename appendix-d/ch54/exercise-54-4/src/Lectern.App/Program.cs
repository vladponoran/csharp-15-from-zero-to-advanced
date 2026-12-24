using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using Lectern;
using Lectern.App;
using Lectern.Services;
using Lectern.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

// 1. The settings: nothing begins before they are right
if (args.FirstOrDefault(arg => !arg.StartsWith("--", StringComparison.Ordinal) || !arg.Contains('=')) is string wrong)
{
    return Refuse(new Problem($"'{wrong}' does not have the form --Name=value"));       // otherwise, it would be ignored without a word
}
Settings settings;
IConfigurationRoot configuration;
try
{
    configuration = new ConfigurationBuilder()
        .SetBasePath(AppContext.BaseDirectory)                                  // next to the program, wherever it is started
        .AddJsonFile("appsettings.json")
        .AddEnvironmentVariables("LECTERN_")
        .AddCommandLine(args)
        .Build();
    SettingsResult read = Settings.Read(configuration);
    if (read is WrongSettings(var problems))
    {
        return Refuse([.. problems]);
    }
    settings = (Settings)read.Value!;
}
catch (Exception e) when (e is IOException or InvalidDataException)             // there is no such file, or it is not JSON
{
    return Refuse(new Problem(e.Message));
}

try
{
    // 2. The objects, from the inside to the outside. What stands behind using is closed in the opposite order
    TimeProvider clock = TimeProvider.System;
    Directory.CreateDirectory(settings.Folder);
    using var log = new FileLog(Path.Combine(settings.Folder, $"lectern-{clock.GetLocalNow():yyyy-MM}.log"), clock);
    using ILoggerFactory loggers = LoggerFactory.Create(builder => builder
        .AddConfiguration(configuration.GetSection("Logging"))
        .AddProvider(log));
    ILogger logger = loggers.CreateLogger("Lectern");

    Result<EventFile> opened = EventFile.Open(Path.Combine(settings.Folder, "events.jsonl"));
    using var file = opened.Value as EventFile;
    Result<Desk> ready = opened is Problem damaged
        ? damaged
        : Desk.Open(new LoggedStore(file!, loggers.CreateLogger<LoggedStore>()), new Rulebook(settings.Policy), clock);
    if (ready is Problem problem)
    {
        logger.NotStarted(problem.Message);
        return Refuse(problem);
    }
    var desk = (Desk)ready.Value!;
    Version? version = typeof(Settings).Assembly.GetName().Version;
    logger.Started(version, desk.History.Count, settings.Workers, settings.Address);

    var services = new ServiceCollection();
    services.AddSingleton(loggers).AddSingleton(typeof(ILogger<>), typeof(Logger<>));
    services.AddSingleton(settings).AddSingleton(clock).AddSingleton(desk);
    services.AddSingleton<HttpMessageHandler>(_ => new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromMinutes(5) });
    services.AddSingleton<ITitleSource>(provider => new LoggedSource(
        OpenLibrary.Create(provider.GetRequiredService<HttpMessageHandler>(), clock, settings.Address, settings.Distance),
        provider.GetRequiredService<ILogger<LoggedSource>>()));
    services.AddSingleton<FrontDesk>();
    services.AddSingleton(provider => new Intake(
        provider.GetRequiredService<FrontDesk>(), provider.GetRequiredService<ITitleSource>(), settings.Workers));
    services.AddSingleton(provider => new Conversation(
        provider.GetRequiredService<FrontDesk>(), provider.GetRequiredService<Intake>(), Console.In, Console.Out, Console.IsInputRedirected));
    try
    {
        // 3. The work
        await using ServiceProvider provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true });
        await provider.GetRequiredService<Conversation>().RunAsync();
        logger.Ended();
        return 0;
    }
    catch (IOException e)                                                       // it could not be written, so it has not happened
    {
        logger.Stopped(e);
        Console.Error.WriteLine($"Lectern stops. What was not confirmed was not carried out: {e.Message}");
        return 3;
    }
    catch (Exception e)                                                         // nobody has expected this one: a mistake in the program
    {
        logger.Failed(e.GetType().Name, e.StackTrace);
        Console.Error.WriteLine("Lectern stops, because it contains a mistake. What was not confirmed was not carried out. The log says where it is.");
        return 4;
    }
}
catch (Exception e) when (e is IOException or UnauthorizedAccessException)      // in use by another program, or protected
{
    return Refuse(new Problem(e.Message));
}

static int Refuse(params ImmutableArray<Problem> problems)
{
    Console.Error.WriteLine($"Lectern does not start: {string.Join(Environment.NewLine + "  ", problems.Select(problem => problem.Message))}");
    return 2;
}

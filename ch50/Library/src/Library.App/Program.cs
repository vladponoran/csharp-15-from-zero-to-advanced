using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using Library;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = Encoding.UTF8;

// 1. The settings: nothing begins before they are right
IConfigurationRoot configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)                                    // next to the program, wherever it is started
    .AddJsonFile("appsettings.json")
    .AddEnvironmentVariables("LIBRARY_")
    .AddCommandLine(args)
    .Build();
if (Settings.Read(configuration.GetSection("Library"), out ImmutableArray<Problem> problems) is not Settings settings)
{
    return Refuse("the settings are wrong", problems);
}

try
{
    // 2. The objects, from the inside to the outside. What stands behind using is closed in the opposite order
    ManualClock? practiceClock = settings.Practice ? Practice.Clock() : null;
    TimeProvider time = practiceClock ?? TimeProvider.System;
    if (settings.Practice)
    {
        await Practice.PrepareAsync(settings.Folder);
    }
    string catalogPath = Path.Combine(settings.Folder, "catalog.json"), membersPath = Path.Combine(settings.Folder, "members.txt");
    if (((string[])[catalogPath, membersPath]).Where(path => !File.Exists(path)).ToArray() is [_, ..] missing)
    {
        return Refuse("there is no data", [.. missing.Select(path => new Problem($"{path} does not exist"))]);
    }
    Result<ImmutableArray<Member>> read = MemberFile.Load(membersPath);
    if (read is not ImmutableArray<Member> members)
    {
        return Refuse("the members cannot be read", [(Problem)read.Value!]);
    }
    using var file = new FileLog(Path.Combine(settings.Folder, "library.log"), time);
    using ILoggerFactory loggers = LoggerFactory.Create(builder => builder
        .AddConfiguration(configuration.GetSection("Logging"))
        .AddProvider(file));
    ILogger logger = loggers.CreateLogger("Library");

    using HttpMessageHandler network = settings.Practice
        ? Practice.Network(time)
        : new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromMinutes(5) };
    var acquisitions = new Acquisitions(
        new SavedCatalog(catalogPath),
        TitleService.Create(network, TimeProvider.System),
        loggers.CreateLogger<Acquisitions>());
    var clock = new LibraryClock(time, settings.Zone);
    Result<SavedDesk> opened = await SavedDesk.OpenAsync(settings.Folder, members, settings.Fines, clock, settings.Hours);
    if (opened is not SavedDesk saved)
    {
        return Refuse("the desk cannot be opened", [(Problem)opened.Value!]);
    }
    using SavedDesk desk = saved;
    if (practiceClock is not null)
    {
        Practice.Continue(practiceClock, desk.Earlier);
    }
    desk.Desk.Activity += (_, e) => logger.DeskReported(e.Kind, e.Member.Id);      // the number of the member, not the name
    var counter = new Counter(desk, acquisitions, clock, loggers.CreateLogger<Counter>(), practiceClock);

    // 3. The work
    logger.Started(BuildInfo.Text, settings.Practice, desk.Earlier.Length);
    foreach (CheckResult check in SelfChecks.Run(typeof(FormatChecks)).Where(check => check.Trouble is not null))
    {
        logger.CheckFailed(check.Claim, check.Trouble);
    }
    Console.WriteLine($"{(settings.Practice ? "PRACTICE. " : "")}{settings.Hours.Describe(clock.Now)}");
    await counter.RunAsync(Console.In, Console.Out, echo: Console.IsInputRedirected);
    logger.Stopped(desk.Desk.FailedListeners);
    return 0;
}
catch (Exception e) when (e is IOException or UnauthorizedAccessException)          // write-protected, or in use by another program
{
    return Refuse("a file cannot be used", [new Problem(e.Message)]);
}

static int Refuse(string title, ImmutableArray<Problem> problems)
{
    Console.Error.WriteLine($"The library stays closed, because {title}.");
    foreach (Problem problem in problems)
    {
        Console.Error.WriteLine($"  {problem.Message}");
    }
    return 2;
}

internal static partial class Log
{
    [LoggerMessage(EventId = 1, Level = LogLevel.Information, Message = "Started: {Build}, practice: {Practice}, {Commands} commands in the journal")]
    public static partial void Started(this ILogger logger, string build, bool practice, int commands);

    [LoggerMessage(EventId = 2, Level = LogLevel.Information, Message = "Stopped, {Failures} listeners have failed")]
    public static partial void Stopped(this ILogger logger, int failures);

    [LoggerMessage(EventId = 3, Level = LogLevel.Error, Message = "Self-check '{Claim}' has failed: {Trouble}")]
    public static partial void CheckFailed(this ILogger logger, string claim, string? trouble);

    [LoggerMessage(EventId = 4, Level = LogLevel.Information, Message = "{Kind} for member {MemberId}")]
    public static partial void DeskReported(this ILogger logger, DeskEventKind kind, int memberId);
}

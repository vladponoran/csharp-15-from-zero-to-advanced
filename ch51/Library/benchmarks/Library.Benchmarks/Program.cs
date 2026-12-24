using System.Diagnostics;
using System.Globalization;
using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Environments;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Running;
using Library;
using Library.Benchmarks;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
string folder = Path.Combine(AppContext.BaseDirectory, "big-library");
await BigLibrary.CreateAsync(folder);
if (args is ["open"])                                                          // once, like a user in the morning
{
    long start = Stopwatch.GetTimestamp();
    using SavedDesk desk = await BigLibrary.OpenAsync(folder);
    Console.WriteLine($"{desk.Earlier.Length} commands, {desk.Skipped.Length} skipped, {desk.Desk.Loans().Count()} books on loan");
    Console.WriteLine($"opened in {Stopwatch.GetElapsedTime(start).TotalSeconds:0.00} s");
    return;
}
BenchmarkSwitcher.FromAssembly(typeof(BigLibrary).Assembly).Run(args, ManualConfig.Create(DefaultConfig.Instance)
    .AddJob(Job.Default.WithId("Library").WithPowerPlan(PowerPlan.UserPowerPlan).WithWarmupCount(3).WithIterationCount(10))
    .HideColumns(Column.Median, Column.Gen0, Column.Gen1, Column.Gen2));

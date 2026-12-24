using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Environments;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Running;
using Perfolizer.Horology;

var job = Job.Default
    .WithId("Book")
    .WithPowerPlan(PowerPlan.UserPowerPlan)                    // leave the settings of the computer alone
    .WithWarmupCount(5)                                        // three lines that save time; leave them out for a serious decision
    .WithIterationCount(10)
    .WithIterationTime(TimeInterval.FromMilliseconds(250));
var config = ManualConfig.Create(DefaultConfig.Instance)
    .AddJob(job)
    .HideColumns(Column.Median, Column.RatioSD, Column.Gen1, Column.Gen2, Column.AllocRatio);
BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args, config);

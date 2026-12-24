using BenchmarkDotNet.Attributes;

namespace Library.Benchmarks;

[MemoryDiagnoser]
public class Opening
{
    private readonly string folder = Path.Combine(AppContext.BaseDirectory, "big-library");

    [GlobalSetup]
    public Task Prepare() => BigLibrary.CreateAsync(folder);

    [Benchmark]
    public object? ReadMembers() => MemberFile.Load(Path.Combine(folder, "members.txt")).Value;

    [Benchmark]
    public async Task<int> OpenDesk()
    {
        using SavedDesk desk = await BigLibrary.OpenAsync(folder);
        return desk.Earlier.Length;
    }
}

// Listing 49.16: exceptions that are expected
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using Xunit;

public class MemberListTests
{
    [Fact]
    public void A_negative_limit_is_refused()
    {
        var e = Assert.Throws<ArgumentOutOfRangeException>("limit", () => new MemberList(-1));
        Assert.Equal(-1, e.ActualValue);
    }

    [Fact]
    public void A_full_list_accepts_nobody()
    {
        var list = new MemberList(1);
        list.Add("Ana");

        Exception e = Assert.Throws<InvalidOperationException>(() => list.Add("Ion"));

        Assert.Equal("the list is full (1 members)", e.Message);
        Assert.Equal(["Ana"], list.Names);                         // and nothing has changed
    }

    [Fact]
    public void Any_argument_exception_will_do() => Assert.ThrowsAny<ArgumentException>(() => new MemberList(1).Add(null!));

    [Fact]
    public void Nothing_is_thrown()
    {
        Exception? e = Record.Exception(() => new MemberList(1).Add("Ana"));
        Assert.Null(e);
    }

    [Fact]
    public async Task Asynchronous_methods_too()
    {
        var list = new MemberList(5);
        var e = await Assert.ThrowsAsync<FileNotFoundException>(() => list.ReadAsync("no-such-file.txt"));
        Assert.EndsWith("no-such-file.txt", e.FileName);
    }
}

public class MemberList
{
    private readonly List<string> names = [];
    private readonly int limit;

    public MemberList(int limit)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(limit);
        this.limit = limit;
    }

    public IReadOnlyList<string> Names => names;

    public void Add(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        if (names.Count == limit)
        {
            throw new InvalidOperationException($"the list is full ({limit} members)");
        }
        names.Add(name);
    }

    public async Task ReadAsync(string path)
    {
        foreach (string line in await File.ReadAllLinesAsync(path))
        {
            Add(line);
        }
    }
}

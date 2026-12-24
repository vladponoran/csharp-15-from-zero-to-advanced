using System.Collections.Immutable;

namespace Library.Tests;

public sealed class MemberFileTests : IDisposable
{
    private readonly string path = Path.Combine(AppContext.BaseDirectory, $"members-{Guid.NewGuid():N}.txt");

    public void Dispose() => File.Delete(path);

    [Fact]
    public void Reads_the_members_in_their_order()
    {
        File.WriteAllLines(path, ["2;Ion", "1;Ana"]);
        var members = (ImmutableArray<Member>)MemberFile.Load(path).Value!;
        Assert.Equal([new Member(2, "Ion"), new Member(1, "Ana")], members);
    }

    [Theory]
    [InlineData("2;Dan")]                                                     // the number is taken
    [InlineData("x;Dan")]
    [InlineData("3")]
    public void Names_the_line_that_is_wrong(string third)
    {
        File.WriteAllLines(path, ["1;Ana", "2;Ion", third]);
        Assert.EndsWith($", line 3: '{third}' is not a new member", ((Problem)MemberFile.Load(path).Value!).Message, StringComparison.Ordinal);
    }
}

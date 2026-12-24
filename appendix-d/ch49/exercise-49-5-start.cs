// Exercise 49.5: what is written can be read?
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using Xunit;

public class TagsTests
{
    [Fact]
    public void Tags_survive() => Assert.Equal(["poetry", "new"], Tags.Read(Tags.Write(["poetry", "new"])));
}

public static class Tags
{
    public static string Write(IEnumerable<string> tags) => string.Join('|', tags);

    public static string[] Read(string text) => text.Split('|');
}

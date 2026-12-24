// Exercise 49.5: what is written can be read
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using System.Text;
using Xunit;

public class TagsTests
{
    [Theory]
    [InlineData("a|b")]
    [InlineData("|", "")]
    [InlineData(@"\")]
    [InlineData(@"a\", "b")]
    [InlineData("")]
    public void Chosen_tags_survive(params string[] tags) => Assert.Equal(tags, Tags.Read(Tags.Write(tags)));

    [Fact]
    public void No_tags_at_all_survive() => Assert.Empty(Tags.Read(Tags.Write([])));

    [Fact]
    public void Random_tags_survive()
    {
        const int seed = 49;
        var random = new Random(seed);
        for (int round = 0; round < 20_000; round++)
        {
            string[] tags = [.. Enumerable.Range(0, random.Next(4)).Select(_ => random.GetString(@"ab|\", random.Next(4)))];
            string text = Tags.Write(tags);
            Assert.True(tags.SequenceEqual(Tags.Read(text)), $"seed {seed}, round {round}: [{string.Join(", ", tags)}] was written as '{text}'");
        }
    }
}

public static class Tags
{
    // Every tag ends with a bar. A bar or a backslash inside a tag gets a backslash in front of it.
    public static string Write(IEnumerable<string> tags) =>
        string.Concat(tags.Select(tag => tag.Replace(@"\", @"\\").Replace("|", @"\|") + "|"));

    public static string[] Read(string text)
    {
        var tags = new List<string>();
        var tag = new StringBuilder();
        for (int i = 0; i < text.Length; i++)
        {
            switch (text[i])
            {
                case '\\' when i + 1 < text.Length:
                    tag.Append(text[++i]);
                    break;
                case '|':
                    tags.Add(tag.ToString());
                    tag.Clear();
                    break;
                default:
                    tag.Append(text[i]);
                    break;
            }
        }
        return [.. tags];
    }
}

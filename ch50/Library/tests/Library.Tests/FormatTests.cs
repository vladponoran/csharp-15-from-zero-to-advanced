namespace Library.Tests;

public class FormatTests
{
    private const int Seed = 2027, Rounds = 100_000;
    private readonly Random random = new(Seed);

    // Every self-check of the library becomes a test, with its claim as the name.
    public static IEnumerable<TheoryDataRow<string>> Claims =>
        SelfChecks.Run(typeof(FormatChecks)).Select(result => new TheoryDataRow<string>(result.Claim));

    [Theory]
    [MemberData(nameof(Claims))]
    public void Self_check(string claim) =>
        Assert.Null(SelfChecks.Run(typeof(FormatChecks)).Single(result => result.Claim == claim).Trouble);

    // The self-checks compare a few chosen texts. A test has the time for many.
    [Fact]
    public void Both_readers_divide_random_lines_in_the_same_way()
    {
        for (int i = 0; i < Rounds; i++)
        {
            string line = random.GetString("a;\" ", random.Next(12));
            var expected = Fields.Split(line).Value as System.Collections.Immutable.ImmutableArray<string>?;
            var actual = new List<string>();
            var reader = new FieldReader(line);
            while (reader.TryRead(out ReadOnlySpan<char> field))
            {
                actual.Add(field is ['"', .. var inner, '"'] ? inner.ToString().Replace("\"\"", "\"") : field.ToString());
            }
            Assert.True(expected is null == reader.IsBroken, $"round {i}, '{line}': only one of them refuses it");
            Assert.True(expected is null || actual.SequenceEqual(expected.Value), $"round {i}, '{line}': {string.Join('|', actual)}");
        }
    }

    [Fact]
    public void Both_kinds_of_ISBN_accept_the_same_texts()
    {
        for (int i = 0; i < Rounds; i++)
        {
            char[] text = "978-0-441-01359-3".ToCharArray();
            for (int changes = random.Next(4); changes > 0; changes--)
            {
                text[random.Next(text.Length)] = "0123456789- x"[random.Next(13)];
            }
            string changed = new(text);
            string? expected = Isbn.Parse(changed).Value as string;
            Assert.True(expected == (IsbnCode.TryParse(changed, out IsbnCode code) ? code.ToString() : null), $"round {i}: '{changed}'");
        }
    }
}

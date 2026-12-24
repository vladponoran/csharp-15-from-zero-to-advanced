namespace Library.Tests;

public class CommandTests
{
    public static IEnumerable<TheoryDataRow<string, Command>> Lines =>
    [
        new("lend 978-0441013593 to 1", new LendCommand("978-0441013593", 1)),
        new("  return   978-0441013593 ", new ReturnCommand("978-0441013593")),
        new("history", new HistoryCommand(3)),
        new("history 7", new HistoryCommand(7)),
        new("date 2028-02-29", new DateCommand(new DateOnly(2028, 2, 29))),
    ];

    [Theory]
    [MemberData(nameof(Lines))]
    public void Is_understood(string line, Command expected) => Assert.Equal(expected, Commands.Parse(line).Value);

    [Theory]
    [InlineData("", "the line is empty")]
    [InlineData("lend x to Ana", "'Ana' is not a member number")]
    [InlineData("history 0", "write: history [<count>]")]
    [InlineData("date 2027-02-29", "write: date <yyyy-mm-dd>")]
    [InlineData("steal 978-0441013593", "cannot understand 'steal' with 1 argument(s)")]
    public void Is_not_understood(string line, string expected) => Assert.Equal(new Problem(expected), Commands.Parse(line).Value);
}

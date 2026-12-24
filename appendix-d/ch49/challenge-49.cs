// Challenge of chapter 49: who tests the tests?
#:package xunit.v3.assert@4.0.4
using Xunit;
using Xunit.Sdk;
using Rule = System.Func<int, bool, int>;

(string Name, Rule Rule)[] mutants =
[
    ("pages >= 800",       (pages, warned) => pages >= 800 ? 28 : warned ? 14 : 21),
    ("pages > 801",        (pages, warned) => pages > 801 ? 28 : warned ? 14 : 21),
    ("pages < 800",        (pages, warned) => pages < 800 ? 28 : warned ? 14 : 21),
    ("never 28",           (pages, warned) => warned ? 14 : 21),
    ("27 instead of 28",   (pages, warned) => pages > 800 ? 27 : warned ? 14 : 21),
    ("!warned",            (pages, warned) => pages > 800 ? 28 : !warned ? 14 : 21),
    ("warned first",       (pages, warned) => warned ? 14 : pages > 800 ? 28 : 21),
    ("pages >= 801",       (pages, warned) => pages >= 801 ? 28 : warned ? 14 : 21),
];

Suite careless = new("careless",
[
    rule => Assert.True(rule(1000, false) > 0),
    rule => Assert.Equal(21, rule(300, false)),
    rule => Assert.InRange(rule(300, true), 1, 21),
]);

Suite careful = new("careful",
[
    rule => Assert.Equal(21, rule(800, false)),
    rule => Assert.Equal(28, rule(801, false)),
    rule => Assert.Equal(14, rule(800, true)),
    rule => Assert.Equal(28, rule(801, true)),
]);

foreach (Suite suite in (Suite[])[careless, careful])
{
    Console.WriteLine($"{suite.Name}: {(suite.Accepts(Rules.LoanDays) ? "accepts the right rule" : "WRONG: refuses the right rule")}");
    string[] survivors = [.. mutants.Where(mutant => suite.Accepts(mutant.Rule)).Select(mutant => mutant.Name)];
    Console.WriteLine($"  {mutants.Length - survivors.Length} of {mutants.Length} mutants killed");
    foreach (string survivor in survivors)
    {
        Console.WriteLine($"  survived: {survivor}");
    }
}

public record Suite(string Name, Action<Rule>[] Tests)
{
    // True if no test notices anything.
    public bool Accepts(Rule rule)
    {
        try
        {
            foreach (Action<Rule> test in Tests)
            {
                test(rule);
            }
            return true;
        }
        catch (XunitException)                                                 // what every assertion throws
        {
            return false;
        }
    }
}

public static class Rules
{
    public static int LoanDays(int pages, bool warned) => pages > 800 ? 28 : warned ? 14 : 21;
}

// Listing 44.14: patterns with mistakes
using System.Text.RegularExpressions;

Try("(Dune|Kim", "a parenthesis is missing");
Try("*.txt", "a wildcard is not a pattern");
Try(@"C:\data\year", "a path is not a pattern either");
Try("[z-a]", "a range the wrong way round");
Try("a{3,2}", "at least three, at most two");
Try("a++", "known from Java and PCRE");
Try(@"(\w)\2", "there is no second group");
Try("[a-z", "the class never ends");
Try("[[:alpha:]]", "valid, but means something else");

static void Try(string pattern, string remark)
{
    try
    {
        _ = new Regex(pattern);
        Console.WriteLine($"{pattern,-13} {remark}\n    no exception");
    }
    catch (RegexParseException e)
    {
        Console.WriteLine($"{pattern,-13} {remark}\n    {e.Error} at {e.Offset}: {e.Message}");
    }
}

// Exercise 44.1: dates in three forms
using System.Globalization;
using System.Text.RegularExpressions;

string letter = """
    We met on 2027-03-26. The next meeting is on 9.4.2027, not on 09.04.2028,
    and the one after it on 16 April 2027. The parcel 12027-03-261 has no date,
    version 1.2.2027.4 has none either, and 31.04.2027 and 30 Smarch 2027 do not exist.
    """.ReplaceLineEndings("\n");                                      // the same positions on every system

foreach (Match m in Dates.Any.Matches(letter))
{
    Console.WriteLine($"{m.Index,3}: {m.Value,-14} {(Dates.Read(m) is DateOnly day ? $"{day:yyyy-MM-dd}" : "not a day in the calendar")}");
}
Console.WriteLine(Dates.Any.Replace(letter, m => Dates.Read(m) is DateOnly day ? $"{day:yyyy-MM-dd}" : m.Value));

static partial class Dates
{
    [GeneratedRegex("""
        (?<! [\w.-] )                                                   # not in the middle of something longer
        (?: (?<year> [0-9]{4} ) - (?<month> [0-9]{2} ) - (?<day> [0-9]{2} )
          | (?<day> [0-9]{1,2} ) \. (?<month> [0-9]{1,2} ) \. (?<year> [0-9]{4} )
          | (?<day> [0-9]{1,2} ) \  (?<name> \p{Lu}\p{Ll}+ ) \  (?<year> [0-9]{4} ) )
        (?! [\w-] | \.\w )                                              # a full stop at the end of a sentence is allowed
        """, RegexOptions.IgnorePatternWhitespace)]
    public static partial Regex Any { get; }

    public static DateOnly? Read(Match m)
    {
        GroupCollection g = m.Groups;
        string month = g["name"].Success ? g["name"].Value : g["month"].Value;
        string form = g["name"].Success ? "yyyy MMMM d" : "yyyy M d";
        return DateOnly.TryParseExact($"{g["year"].Value} {month} {g["day"].Value}", form, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly day) ? day : null;
    }
}

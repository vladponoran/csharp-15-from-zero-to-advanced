// Listing 44.1: looking for a form, by hand and with a pattern
using System.Text.RegularExpressions;

string text = "Ana returned 978-0441013593 on 2027-03-26 and borrowed 978-0141439587 until 2027-04-16.";

// By hand: every position could be the beginning of a date
var found = new List<string>();
for (int start = 0; start + 10 <= text.Length; start++)
{
    if (IsDate(text.Substring(start, 10)))
    {
        found.Add(text.Substring(start, 10));
    }
}
Console.WriteLine($"by hand:        {string.Join(", ", found)}");

// With a pattern: four digits, a hyphen, two digits, a hyphen, two digits
MatchCollection dates = Regex.Matches(text, @"\d\d\d\d-\d\d-\d\d");
Console.WriteLine($"with a pattern: {string.Join(", ", dates.Select(m => m.Value))}");

// Another question needs only another pattern
Console.WriteLine($"ISBNs:          {string.Join(", ", Regex.Matches(text, @"97[89]-\d{10}").Select(m => m.Value))}");
Console.WriteLine($"is there a date? {Regex.IsMatch(text, @"\d\d\d\d-\d\d-\d\d")}, and here? {Regex.IsMatch("in spring", @"\d\d\d\d-\d\d-\d\d")}");

static bool IsDate(string piece)
{
    for (int i = 0; i < piece.Length; i++)
    {
        bool fits = i is 4 or 7 ? piece[i] == '-' : char.IsDigit(piece[i]);
        if (!fits)
        {
            return false;
        }
    }
    return true;
}

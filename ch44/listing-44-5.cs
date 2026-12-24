// Listing 44.5: greedy, lazy, and exact
using System.Text.RegularExpressions;

string text = """He read "Dune", "Kim" and "Emma" in May.""";

Show("""
    ".*"
    """);                                                          // as much as possible
Show("""
    ".*?"
    """);                                                          // as little as possible
Show("""
    "[^"]*"
    """);                                                          // anything but a quotation mark

text = "from 5 to 1250";
Show(@"\d+");
Show(@"\d+?");                                                     // nothing asks for more, so one digit is enough
Show(@"\d+?$");                                                    // the end of the text asks for more

text = "<b>new</b> and <b>old";
Show("<b>.*?</b>");
text = "<b>new and <b>old</b>";
Show("<b>.*?</b>");                                                // lazy does not mean shortest
Show("<b>[^<]*</b>");

void Show(string pattern) =>
    Console.WriteLine($"{pattern,-12} {string.Join(" ", Regex.Matches(text, pattern).Select(m => $"[{m.Value}]"))}");

// Listing 44.4: how often?
using System.Text.RegularExpressions;

string text = "a ab abb abbb abbbb abab";

Show("ab?");                                                       // at most one b
Show("ab*");                                                       // any number, also none
Show("ab+");                                                       // at least one
Show("ab{2}");                                                     // exactly two
Show("ab{2,}");                                                    // at least two
Show("ab{2,3}");                                                   // two or three
Show("(?:ab)+");                                                   // the group is repeated, not only the b
Show(@"\bab{2}\b");                                                // exactly two, and then the word is over

text = "pay 5, 50 or 1250 euros, not {,3}";
Show(@"\d+");
Show(@"\d{2}");
Show("{,3}");                                                      // no quantifier in .NET: these are four ordinary characters

void Show(string pattern) =>
    Console.WriteLine($"{pattern,-12} {string.Join(" ", Regex.Matches(text, pattern).Select(m => $"[{m.Value}]"))}");

// Listing 44.20: splitting at a pattern
using System.Text.RegularExpressions;

string line = "Dune ;Kim,Emma ;  Persuasion";
Show(line.Split([';', ','], StringSplitOptions.TrimEntries));      // enough here
Show(Regex.Split(line, @"\s*[;,]\s*"));

Show(Regex.Split("12+3-45", "[-+]"));                              // the separators are lost
Show(Regex.Split("12+3-45", "([-+])"));                            // a group keeps them
Show(Regex.Split("MyFirstClassName", "(?<!^)(?=[A-Z])"));          // at places, so nothing is lost
Show(Regex.Split(",Ana,,Ion,", ","));                              // empty pieces, as with string.Split
Show(Regex.Split("no separator", ","));
Show(new Regex(@"\s+").Split("return 978-0441013593 with a torn page", 3));
Show([.. Regex.Matches("one, two;  three!", @"\w+").Select(m => m.Value)]);        // often clearer: say what you want

static void Show(string[] parts) => Console.WriteLine($"{parts.Length}: {string.Join(" ", parts.Select(p => $"[{p}]"))}");

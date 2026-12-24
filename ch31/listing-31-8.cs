// Listing 31.8: the other clauses of query syntax: let, a second from, into, and a typed range variable
using System.Collections;

Author[] authors =
[
    new("Austen", 1775, ["Emma", "Persuasion", "Pride and Prejudice"]),
    new("Le Guin", 1929, ["The Dispossessed", "The Left Hand of Darkness"]),
    new("Herbert", 1920, ["Dune"]),
];

// let: a value computed once per item and named, for use in the later clauses
var longNames =
    from a in authors
    let titles = string.Join(", ", a.Titles)
    where titles.Length > 20
    orderby titles.Length descending
    select $"{a.Name} ({titles.Length} characters): {titles}";
Console.WriteLine(string.Join("\n", longNames));

// A second from: every combination of an author and one of the author's titles (SelectMany)
var pairs =
    from a in authors
    from t in a.Titles
    where t.Length <= 10
    select $"{t} by {a.Name}";
Console.WriteLine(string.Join(" | ", pairs));
var samePairs = authors
    .SelectMany(a => a.Titles, (a, t) => (Author: a, Title: t))
    .Where(x => x.Title.Length <= 10)
    .Select(x => $"{x.Title} by {x.Author.Name}");
Console.WriteLine(string.Join(" | ", samePairs));

// SelectMany with one function flattens a sequence of sequences
Console.WriteLine($"all titles: {string.Join(", ", authors.SelectMany(a => a.Titles))}");

// into: the query continues after select, with a new range variable; the old one is gone
var initials =
    from a in authors
    select a.Name[0] into initial
    where initial != 'H'
    select char.ToLowerInvariant(initial);
Console.WriteLine($"initials: {string.Join(" ", initials)}");

// A typed range variable calls Cast<T>: the way to query an old, non-generic collection
ArrayList years = [1965, 1815, 1974];
var modern = from int y in years where y > 1900 select y;
Console.WriteLine($"modern years: {string.Join(" ", modern)}");

record Author(string Name, int Born, string[] Titles);

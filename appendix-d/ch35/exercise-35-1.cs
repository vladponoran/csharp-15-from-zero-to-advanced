// Exercise 35.1: the arguments of a command-line tool, read with list patterns
string[][] calls =
[
    [],
    ["--version"],
    ["add", "Dune"],
    ["add", "Dune", "#scifi", "#classic"],
    ["add", "Dune", "scifi"],
    ["remove", "12"],
    ["remove", "twelve"],
    ["list"],
    ["list", "--sort", "year"],
    ["list", "--sort", "colour"],
    ["--verbose", "--verbose", "list"],
    ["export", "a.csv", "b.csv"],
];
foreach (string[] words in calls)
{
    Console.WriteLine($"{"[" + string.Join(" ", words) + "]",-32} {Describe(words)}");
}

static string Describe(string[] words) => words switch
{
    [] => "help: add, remove, list",
    ["--version" or "-v"] => "version 1.0",
    ["--verbose", .. var rest] => $"verbose: {Describe(rest)}",
    ["add", var title] => $"add '{title}' without tags",
    ["add", var title, .. var tags] when tags.All(t => t is ['#', _, ..]) => $"add '{title}' with {tags.Length} tags",
    ["add", _, ..] => "error: tags start with #",
    ["remove", var id] when int.TryParse(id, out int number) => $"remove #{number}",
    ["remove", var id] => $"error: '{id}' is not a number",
    ["list"] => "list by title",
    ["list", "--sort", ("title" or "year" or "author") and var key] => $"list by {key}",
    ["list", "--sort", var key] => $"error: cannot sort by {key}",
    [var command, .. var rest] => $"error: unknown command '{command}' with {rest.Length} argument(s)",
};

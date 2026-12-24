// Listing 34.12: positional patterns on tuples: decisions that depend on several values
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// Listing 7.8 built the key "rock-scissors"; a tuple keeps the two values apart, and each position has its own pattern
static string Play(string me, string other) => (me, other) switch
{
    var (a, b) when a == b => "draw",
    ("rock", "scissors") or ("scissors", "paper") or ("paper", "rock") => "you win",
    ("rock" or "paper" or "scissors", "rock" or "paper" or "scissors") => "you lose",
    _ => "not a move",
};
Console.WriteLine($"rock vs scissors: {Play("rock", "scissors")}, paper vs scissors: {Play("paper", "scissors")}, " +
                  $"paper vs paper: {Play("paper", "paper")}, rock vs lizard: {Play("rock", "lizard")}");

// Any pattern can stand in a position: constants, relational patterns, types, discards, var
static decimal Ticket(int age, DayOfWeek day, bool member) => (age, day, member) switch
{
    (< 3, _, _) => 0m,
    (_, _, true) => 2m,
    (< 18, DayOfWeek.Saturday or DayOfWeek.Sunday, _) => 3m,
    (< 18, _, _) or (>= 65, _, _) => 4m,
    (_, DayOfWeek.Wednesday, _) => 5m,
    _ => 8m,
};
foreach (var (age, day, member) in new[] { (2, DayOfWeek.Monday, false), (30, DayOfWeek.Monday, true), (12, DayOfWeek.Sunday, false),
                                           (70, DayOfWeek.Friday, false), (40, DayOfWeek.Wednesday, false), (40, DayOfWeek.Friday, false) })
{
    Console.Write($"{age}/{day.ToString()[..3]}/{(member ? "m" : "-")}: {Ticket(age, day, member)}  ");
}
Console.WriteLine();

// The elements of a tuple can be named in the pattern; the names are checked, in order, against the tuple's own
(string Title, int Copies, int OnLoan) stock = ("Dune", 3, 3);
string state = stock switch
{
    (Title: var t, Copies: 0, OnLoan: _) => $"{t}: not in the collection",
    (_, var copies, var lent) when lent == copies => $"{stock.Title}: all {copies} copies on loan",
    (_, var copies, var lent) => $"{stock.Title}: {copies - lent} of {copies} on the shelf",
};
Console.WriteLine(state);

// A tuple pattern can declare one variable for the whole tuple, and combine with and/or
var size = (Width: 1920, Height: 1080);
if (size is (> 0, > 0) and (var w, var h) whole)
{
    Console.WriteLine($"{whole}: {w}x{h}, landscape: {size is var (x, y) && x > y}");
}

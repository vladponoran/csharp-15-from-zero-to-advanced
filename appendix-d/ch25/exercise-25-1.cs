// Exercise 25.1: an interval of any comparable type
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var sixties = new Interval<int>(1960, 1969);
var seventies = new Interval<int>(1970, 1979);
var lateSixties = new Interval<int>(1965, 1972);

Console.WriteLine($"{sixties} contains 1965: {sixties.Contains(1965)}, 1970: {sixties.Contains(1970)}");
Console.WriteLine($"overlaps: {sixties.Overlaps(lateSixties)}, {sixties.Overlaps(seventies)}");
Console.WriteLine($"intersection: {sixties.Intersect(lateSixties)}, {sixties.Intersect(seventies)?.ToString() ?? "(none)"}");

var loan = new Interval<DateOnly>(new(2027, 1, 6), new(2027, 1, 27));
var holiday = new Interval<DateOnly>(new(2027, 1, 20), new(2027, 2, 3));
Console.WriteLine($"loan and holiday share {loan.Intersect(holiday)}");

var shelf = new Interval<string>("D", "F");
Console.WriteLine($"shelf D-F holds Dune: {shelf.Contains("Dune")}, Emma: {shelf.Contains("Emma")}, Walden: {shelf.Contains("Walden")}");

try
{
    _ = new Interval<int>(2000, 1999);
}
catch (ArgumentException e)
{
    Console.WriteLine(e.Message);
}

readonly record struct Interval<T> where T : IComparable<T>
{
    public Interval(T start, T end)
    {
        if (start.CompareTo(end) > 0)
        {
            throw new ArgumentException($"The start {start} comes after the end {end}.");
        }
        Start = start;
        End = end;
    }

    public T Start { get; }
    public T End { get; }

    public bool Contains(T value) => value.CompareTo(Start) >= 0 && value.CompareTo(End) <= 0;

    public bool Overlaps(Interval<T> other) => Start.CompareTo(other.End) <= 0 && other.Start.CompareTo(End) <= 0;

    public Interval<T>? Intersect(Interval<T> other)
    {
        if (!Overlaps(other))
        {
            return null;
        }
        T start = Start.CompareTo(other.Start) >= 0 ? Start : other.Start;
        T end = End.CompareTo(other.End) <= 0 ? End : other.End;
        return new Interval<T>(start, end);
    }

    public override string ToString() => $"[{Start}..{End}]";
}

// Exercise 52.1: a school kitchen, written for C# 14
var known = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
foreach (string name in (string[])["Ana", "Ion", "Mia"])
{
    known.Add(name);
}

object[] orders = [new Soup("tomato", 2), new Sandwich("ANA", ["cheese", "egg"]), "no nuts on Tuesday", new Sandwich("Zoe", ["ham"]), new Soup("pea", 0)];
foreach (object order in orders)
{
    Console.WriteLine(Describe(order));
}

string[] week = ["soup,rice", "soup,fish,rice", "pasta"];
int fishDay = -1;
bool found = false;
for (int day = 0; day < week.Length && !found; day++)
{
    foreach (string dish in week[day].Split(','))
    {
        if (dish == "fish")
        {
            fishDay = day;
            found = true;
            break;
        }
    }
}
int allergens = 0b0110;
Console.WriteLine($"fish on day {fishDay}, egg: {Allergens.Contains(allergens, 1)}, nuts: {Allergens.Contains(allergens, 3)}");

string Describe(object order)
{
    switch (order)
    {
        case Soup { Bowls: > 0 } soup: return $"{soup.Bowls} x {soup.Kind} soup";
        case Sandwich sandwich when known.Contains(sandwich.For): return $"sandwich with {string.Join(" and ", sandwich.With)}";
        case Sandwich sandwich: return $"who is {sandwich.For}?";
        case string note: return $"note: {note}";
        default: throw new InvalidOperationException($"unknown order {order}");
    }
}

public abstract record Meal;
public record Soup(string Kind, int Bowls) : Meal;
public record Sandwich(string For, string[] With) : Meal;

public static class Allergens
{
    public static bool Contains(int set, int bit) => (set & 1 << bit) != 0;
}

// Exercise 52.1 (solution): a school kitchen, written for C# 15
HashSet<string> known = [with(StringComparer.OrdinalIgnoreCase), "Ana", "Ion", "Mia"];

Order[] orders = [new Soup("tomato", 2), new Sandwich("ANA", ["cheese", "egg"]), "no nuts on Tuesday", new Sandwich("Zoe", ["ham"]), new Soup("pea", 0)];
foreach (Order order in orders)
{
    Console.WriteLine(Describe(order));
}

string[] week = ["soup,rice", "soup,fish,rice", "pasta"];
int fishDay = -1;
days:
for (int day = 0; day < week.Length; day++)
{
    foreach (string dish in week[day].Split(','))
    {
        if (dish == "fish")
        {
            fishDay = day;
            break days;
        }
    }
}
int allergens = 0b0110;
Console.WriteLine($"fish on day {fishDay}, egg: {allergens[1]}, nuts: {allergens[3]}");

string Describe(Order order) => order switch
{
    Soup { Bowls: > 0 } soup => $"{soup.Bowls} x {soup.Kind} soup",
    Soup soup => $"{soup.Kind} soup, but for nobody",
    Sandwich sandwich when known.Contains(sandwich.For) => $"sandwich with {string.Join(" and ", sandwich.With)}",
    Sandwich sandwich => $"who is {sandwich.For}?",
    string note => $"note: {note}",
    null => "an empty order",
};

public closed record Meal;
public sealed record Soup(string Kind, int Bowls) : Meal;
public sealed record Sandwich(string For, string[] With) : Meal;
public union Order(Meal, string);

public static class Allergens
{
    extension(int set)
    {
        public bool this[int bit] => (set & 1 << bit) != 0;
    }
}

// Exercise 11.2 (solution): SQL-style comparisons with unknown values
int?[] ages = [25, 41, null, 35];
string?[] cities = ["Iasi", "Cluj", "Cluj", null];

for (int i = 0; i < ages.Length; i++)
{
    bool csharp = ages[i] > 30;                     // C#: a lifted comparison gives bool, null -> false
    bool? sql = GreaterThan(ages[i], 30);           // SQL: unknown stays unknown
    bool? inCluj = EqualsText(cities[i], "Cluj");
    bool? both = sql & inCluj;                      // SQL's AND
    Console.WriteLine($"age {Show(ages[i]),-4} city {cities[i] ?? "null",-5} | C# age > 30: {csharp,-5} | SQL age > 30: {Show(sql),-7} | AND city = 'Cluj': {Show(both)}");
}

int selected = 0, rejected = 0, unknown = 0;
foreach (int? age in ages)
{
    switch (GreaterThan(age, 30))
    {
        case true: selected++; break;
        case false: rejected++; break;
        case null: unknown++; break;
    }
}
Console.WriteLine($"WHERE age > 30 selects {selected}; NOT (age > 30) selects {rejected}; {unknown} row(s) appear in neither");

static bool? GreaterThan(int? left, int right) => left.HasValue ? left.Value > right : null;

static bool? EqualsText(string? left, string right) => left is null ? null : left == right;

static string Show(object? value) => value switch
{
    null => "null",
    bool b => b ? "true" : "false",
    _ => value.ToString() ?? "",
};

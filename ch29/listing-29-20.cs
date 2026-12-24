// Listing 29.20: loop variables captured by lambdas
List<Func<int>> fromFor = [];
for (int i = 0; i < 3; i++)
{
    fromFor.Add(() => i);                    // one variable i for the whole loop
}

List<Func<int>> fromForCopy = [];
for (int i = 0; i < 3; i++)
{
    int copy = i;                            // a new variable in every iteration
    fromForCopy.Add(() => copy);
}

List<Func<int>> fromForeach = [];
foreach (int i in (int[])[0, 1, 2])
{
    fromForeach.Add(() => i);                // foreach: a new i in every iteration (since C# 5)
}

List<Func<int>> fromWhile = [];
int n = 0;
while (n < 3)
{
    fromWhile.Add(() => n);                  // n is declared outside the loop: shared
    n++;
}

Console.WriteLine($"for:           {CallAll(fromFor)}");
Console.WriteLine($"for with copy: {CallAll(fromForCopy)}");
Console.WriteLine($"foreach:       {CallAll(fromForeach)}");
Console.WriteLine($"while:         {CallAll(fromWhile)}");

static string CallAll(List<Func<int>> functions)
{
    List<int> results = functions.ConvertAll(f => f());   // call each function, keep the results
    return string.Join(" ", results);
}

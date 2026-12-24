// Listing 32.16: Skip, SkipWhile, SkipLast, TakeLast and Take with a range
int[] numbers = [3, 8, 12, 5, 20, 7, 15, 1];

Console.WriteLine($"Take(3):        {string.Join(" ", numbers.Take(3))}");
Console.WriteLine($"Skip(3):        {string.Join(" ", numbers.Skip(3))}");
Console.WriteLine($"TakeLast(3):    {string.Join(" ", numbers.TakeLast(3))}");
Console.WriteLine($"SkipLast(3):    {string.Join(" ", numbers.SkipLast(3))}");

// Take with a range: any slice, with indices from the start or from the end
Console.WriteLine($"Take(2..5):     {string.Join(" ", numbers.Take(2..5))}");
Console.WriteLine($"Take(^3..):     {string.Join(" ", numbers.Take(^3..))}");
Console.WriteLine($"Take(1..^1):    {string.Join(" ", numbers.Take(1..^1))}");

// SkipWhile skips only the first run of items that satisfy the condition; Where looks at every item
Console.WriteLine($"SkipWhile(<10): {string.Join(" ", numbers.SkipWhile(n => n < 10))}");
Console.WriteLine($"Where(>=10):    {string.Join(" ", numbers.Where(n => n >= 10))}");
Console.WriteLine($"TakeWhile(<10): {string.Join(" ", numbers.TakeWhile(n => n < 10))}");

// Counts out of range are not errors: too many gives everything or nothing, a negative count means 0
Console.WriteLine($"Take(100): {numbers.Take(100).Count()} items, Skip(100): {numbers.Skip(100).Count()} items, Skip(-5): {numbers.Skip(-5).Count()} items, Take(-5): {numbers.Take(-5).Count()} items");

// Paging: Skip the pages before, Take one page
string[] titles = ["Dune", "Emma", "Kim", "Ulysses", "Beloved", "Ivanhoe", "Persuasion"];
const int PageSize = 3;
int pageCount = (titles.Length + PageSize - 1) / PageSize;
for (int page = 0; page < pageCount; page++)
{
    Console.WriteLine($"page {page + 1} of {pageCount}: {string.Join(", ", titles.Skip(page * PageSize).Take(PageSize))}");
}

// On an endless sequence, Skip and SkipLast work, but TakeLast would never finish
Console.WriteLine($"squares 11 to 15: {string.Join(" ", Naturals().Select(n => n * n).Skip(10).Take(5))}");

static IEnumerable<int> Naturals()
{
    for (int n = 1; ; n++)
    {
        yield return n;
    }
}

// Listing 25.2: the struct constraint, and what it does to T?
int[] years = [1965, 1969];
int[] noYears = [];
DateOnly[] dates = [new(2027, 1, 6)];

int? firstYear = Values.FirstOrNull(years);
int? missing = Values.FirstOrNull(noYears);
Console.WriteLine($"first year: {firstYear}, has value: {firstYear.HasValue}");
Console.WriteLine($"no years:   has value: {missing.HasValue}, or 0: {missing ?? 0}");
Console.WriteLine($"first date: {Values.FirstOrNull(dates):yyyy-MM-dd}");

int?[] answers = [3, null, 5, null];
Console.WriteLine($"answered: {Values.CountValues(answers)} of {answers.Length}, second or -1: {Values.ValueOr(answers[1], -1)}");
Console.WriteLine($"T? is {Values.NameOfNullable<int>()}, unconstrained T? is {Values.NameOfUnconstrained<int>()}");

static class Values
{
    public static T? FirstOrNull<T>(T[] items) where T : struct =>
        items.Length > 0 ? items[0] : null;               // T? is Nullable<T> here

    public static int CountValues<T>(T?[] items) where T : struct
    {
        int count = 0;
        foreach (T? item in items)
        {
            if (item.HasValue)                            // the members of Nullable<T> are available
            {
                count++;
            }
        }
        return count;
    }

    public static T ValueOr<T>(T? item, T fallback) where T : struct =>
        item ?? fallback;                                 // ?? works on Nullable<T>

    public static string NameOfNullable<T>() where T : struct => typeof(T?).Name;

    public static string NameOfUnconstrained<T>() => typeof(T?).Name;
}

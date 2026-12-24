// Listing 7.9: when no arm matches
#pragma warning disable CS8509
static string Season(int month) => month switch
{
    12 or 1 or 2 => "winter",
    >= 3 and <= 5 => "spring",
    >= 6 and <= 8 => "summer",
    >= 9 and <= 11 => "autumn"
};
#pragma warning restore CS8509

Console.WriteLine($"month 4: {Season(4)}");
try
{
    Console.WriteLine($"month 13: {Season(13)}");
}
catch (Exception e)
{
    Console.WriteLine($"{e.GetType().FullName}: {e.Message}");
}

static string SeasonOrThrow(int month) => month switch
{
    12 or 1 or 2 => "winter",
    >= 3 and <= 5 => "spring",
    >= 6 and <= 8 => "summer",
    >= 9 and <= 11 => "autumn",
    _ => throw new ArgumentOutOfRangeException(nameof(month), month, "Month must be between 1 and 12.")
};
try
{
    Console.WriteLine(SeasonOrThrow(0));
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

bool flag = false;
string text = flag switch
{
    true => "yes",
    false => "no"
};
Console.WriteLine($"a bool switch with true and false is complete: {text}");

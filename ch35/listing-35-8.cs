// Listing 35.8: enums are never complete without a discard
using System.Runtime.CompilerServices;

// Every named member has an arm, and the compiler still warns: CS8524
static string Kind(DayOfWeek day) => day switch
{
    DayOfWeek.Saturday or DayOfWeek.Sunday => "weekend",
    DayOfWeek.Monday or DayOfWeek.Tuesday or DayOfWeek.Wednesday or DayOfWeek.Thursday or DayOfWeek.Friday => "weekday",
};

// The usual answer: a final arm that rejects values outside the enum, with a clear message
static string Checked(DayOfWeek day) => day switch
{
    DayOfWeek.Saturday or DayOfWeek.Sunday => "weekend",
    >= DayOfWeek.Monday and <= DayOfWeek.Friday => "weekday",
    _ => throw new ArgumentOutOfRangeException(nameof(day), day, "not a day of the week"),
};

// [Flags]: the combinations are values too, and the compiler counts them as unnamed
static string Access(Rights rights) => rights switch
{
    Rights.None => "no access",
    Rights.Read => "read only",
    Rights.Write => "write only",
    Rights.Read | Rights.Write => "read and write",
};

DayOfWeek[] days = [DayOfWeek.Sunday, DayOfWeek.Wednesday, (DayOfWeek)7];
foreach (DayOfWeek day in days)
{
    Console.Write($"{day}: defined {Enum.IsDefined(day)}, ");
    try
    {
        Console.Write($"Kind {Kind(day)}, ");
    }
    catch (SwitchExpressionException e)
    {
        Console.Write($"Kind threw for {e.UnmatchedValue}, ");
    }
    try
    {
        Console.WriteLine($"Checked {Checked(day)}");
    }
    catch (ArgumentOutOfRangeException e)
    {
        Console.WriteLine($"Checked threw: {e.Message.Split('(')[0].Trim()}");
    }
}
Console.WriteLine($"{Access(Rights.Read | Rights.Write)}; (Rights)4 is a valid value that prints as {(Rights)4}");

[Flags]
enum Rights { None = 0, Read = 1, Write = 2 }

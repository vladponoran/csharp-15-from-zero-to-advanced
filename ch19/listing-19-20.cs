// Listing 19.20: declaring enums, their values and conversions
Priority p = Priority.High;
Console.WriteLine($"{p} = {(int)p}");
Console.WriteLine($"Low = {(int)Priority.Low}, Normal = {(int)Priority.Normal}, Urgent = {(int)Priority.Urgent}");
Console.WriteLine($"Critical: {Priority.Critical}, same value as Urgent: {Priority.Critical == Priority.Urgent}");

Priority fromNumber = (Priority)2;            // explicit conversion from int
Priority undefined = (Priority)42;            // any int converts, even without a name
Console.WriteLine($"(Priority)2 = {fromNumber}, (Priority)42 = {undefined}");

Priority zero = 0;                            // the constant 0 converts implicitly
Priority unset = default;
Console.WriteLine($"zero: {zero}, default: {unset}");

Status status = default;                      // Status has no member with value 0
Console.WriteLine($"default(Status): {status}, Draft == default: {Status.Draft == default}");

Level level = Level.Max;
Console.WriteLine($"Level.Max = {(byte)level}, size: {sizeof(Level)} byte, underlying type: {Enum.GetUnderlyingType(typeof(Level)).Name}");

Console.WriteLine($"Priority is a value type: {typeof(Priority).IsValueType}, base type: {typeof(Priority).BaseType}");

enum Priority
{
    Low = 1,
    Normal,                                   // 2: one more than the previous
    High,                                     // 3
    Urgent = 10,
    Critical = Urgent                         // a second name for 10
}

enum Status
{
    Draft = 1,
    Published,
    Archived
}

enum Level : byte
{
    Min = 0,
    Max = 255
}

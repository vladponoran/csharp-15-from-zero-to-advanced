// Listing 9.5: ref and out parameters
int a = 1, b = 2;
Swap(ref a, ref b);
Console.WriteLine($"after Swap: a = {a}, b = {b}");

int quotient = Divide(17, 5, out int remainder);       // out variable declared in the call
Console.WriteLine($"17 / 5 = {quotient}, remainder {remainder}");

Divide(23, 4, out _);                                   // a discard: the remainder is not needed

int hours, minutes;                                     // not initialized: allowed for out
if (TryParseTime("09:45", out hours, out minutes))
{
    Console.WriteLine($"09:45 -> {hours} h {minutes} min");
}
foreach (string text in (string[])["7:5", "24:00", "noon", "12:3x"])
{
    bool ok = TryParseTime(text, out int h, out int m);
    Console.WriteLine($"{text,-6} -> {(ok ? $"{h} h {m} min" : "invalid")} (h = {h}, m = {m})");
}

int[] data = [5, 9, 2];
GrowArray(ref data, 5);
Console.WriteLine($"after GrowArray: Length = {data.Length}, last = {data[4]}");

static void Swap(ref int x, ref int y)
{
    int temporary = x;
    x = y;
    y = temporary;
}

static int Divide(int dividend, int divisor, out int remainder)
{
    remainder = dividend % divisor;     // must be assigned before the method returns
    return dividend / divisor;
}

static bool TryParseTime(string text, out int hours, out int minutes)
{
    hours = 0;
    minutes = 0;
    int colon = text.IndexOf(':');
    if (colon < 0)
    {
        return false;
    }
    if (!int.TryParse(text.Substring(0, colon), out hours) ||
        !int.TryParse(text.Substring(colon + 1), out minutes))
    {
        return false;
    }
    return hours is >= 0 and < 24 && minutes is >= 0 and < 60;
}

static void GrowArray(ref int[] values, int newLength)
{
    int[] bigger = new int[newLength];
    for (int i = 0; i < values.Length; i++)
    {
        bigger[i] = values[i];
    }
    bigger[newLength - 1] = -1;
    values = bigger;                    // replaces the caller's array
}

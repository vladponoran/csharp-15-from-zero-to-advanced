// Listing 9.12: expression-bodied methods and nested local functions
Console.WriteLine(Describe([3, 8, 1, 9, 4]));
Console.WriteLine(Describe([]));
Console.WriteLine(CountWords("  local   functions keep helpers  private "));
try
{
    Console.WriteLine(Median([5, 1, 3]));
}
catch (NotImplementedException e)
{
    Console.WriteLine($"NotImplementedException: {e.Message}");
}

// An expression-bodied method whose expression is a throw: a placeholder for later work
static int Median(int[] values) => throw new NotImplementedException("Median is planned for version 2.");

static string Describe(int[] values)
{
    if (values.Length == 0)
    {
        return "no values";
    }
    return $"min {Smallest()}, max {Largest()}, range {Largest() - Smallest()}";

    // Local functions: declared inside Describe, visible only there.
    // They are not static, so they can use the parameter 'values' of Describe.
    int Smallest()
    {
        int result = values[0];
        foreach (int v in values)
        {
            if (v < result)
            {
                result = v;
            }
        }
        return result;
    }

    int Largest()
    {
        int result = values[0];
        foreach (int v in values)
        {
            if (v > result)
            {
                result = v;
            }
        }
        return result;
    }
}

static int CountWords(string text)
{
    int count = 0;
    bool inWord = false;
    foreach (char c in text)
    {
        if (IsSeparator(c))
        {
            inWord = false;
        }
        else if (!inWord)
        {
            inWord = true;
            count++;            // the first letter of a new word
        }
    }
    return count;

    // A static local function: it can use only its own parameters.
    static bool IsSeparator(char ch) => ch == ' ' || ch == '\t';
}

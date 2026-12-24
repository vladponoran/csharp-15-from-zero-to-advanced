// Listing 7.2: nested if statements and the dangling else
foreach (int n in (int[])[5, -5, 0])
{
    // The else belongs to the nearest if: the indentation is misleading.
    if (n >= 0)
        if (n > 0)
            Console.WriteLine($"{n}: positive");
    else
        Console.WriteLine($"{n}: zero (the else belongs to the inner if)");

    // With braces, the meaning is the one the indentation suggests.
    if (n >= 0)
    {
        if (n > 0)
        {
            Console.WriteLine($"{n}: positive");
        }
    }
    else
    {
        Console.WriteLine($"{n}: negative");
    }
}


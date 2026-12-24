// Listing 7.6: leaving a switch section: break, return, throw, goto case
Console.WriteLine(Describe(1));
Console.WriteLine(Describe(2));
Console.WriteLine(Describe(3));
try
{
    Console.WriteLine(Describe(-1));
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"Exception: {e.Message}");
}

int level = 3;
Console.Write("Level 3 unlocks:");
switch (level)
{
    case 3:
        Console.Write(" gold");
        goto case 2;
    case 2:
        Console.Write(" silver");
        goto case 1;
    case 1:
        Console.Write(" bronze");
        break;
    default:
        Console.Write(" nothing");
        break;
}
Console.WriteLine();

foreach (string command in (string[])["save", "help", "print", "exit"])
{
    switch (command)
    {
        case "save":
            Console.WriteLine("save: document saved");
            break;
        case "exit":
            Console.WriteLine("exit: goodbye");
            break;
        case "help":
            Console.WriteLine("help: known commands are save and exit");
            goto default;
        default:
            Console.WriteLine($"{command}: the document was not changed");
            break;
    }
}

static string Describe(int n)
{
    switch (n)
    {
        case 1:
            return "one";
        case 2:
            {
                string word = "two";
                return word.ToUpperInvariant();
            }
        case < 0:
            throw new ArgumentOutOfRangeException(nameof(n), "must not be negative");
        default:
            return "many";
    }
}

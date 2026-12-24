// Listing 7.5: the switch statement
int[] codes = [200, 201, 301, 404, 418, 500, 0];

foreach (int code in codes)
{
    string meaning;
    switch (code)
    {
        case 200:
        case 201:
            meaning = "success";
            break;
        case 301:
            meaning = "moved";
            break;
        case 404:
            meaning = "not found";
            break;
        case 500:
            meaning = "server error";
            break;
        default:
            meaning = "unknown";
            break;
    }
    Console.WriteLine($"{code}: {meaning}");
}

string command = "STOP";
switch (command.ToLowerInvariant())
{
    case "start":
        Console.WriteLine("Starting");
        break;
    case "stop":
    case "quit":
        Console.WriteLine("Stopping");
        break;
}

char key = 'q';
switch (key)
{
    default:
        Console.WriteLine("default can be written first; it still runs last");
        break;
    case 'q':
        Console.WriteLine("q pressed");
        break;
}

string? input = null;
switch (input)
{
    case null:
        Console.WriteLine("case null matches a null string");
        break;
    case "":
        Console.WriteLine("empty");
        break;
}

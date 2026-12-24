// Exercise 22.3: commands for a reading list, parsed into a union
string[] input =
[
    "add Dune", "add Emma", "add Walden", "list", "remove Emma",
    "remove Ulysses", "add Ulysses", "add Hamlet", "add Dune", "clear", "list", "", "add",
];

ReadingList list = new ReadingList(capacity: 3);
foreach (string line in input)
{
    Command command = Command.Parse(line);
    Console.WriteLine($"{"\"" + line + "\"",-16} {list.Execute(command)}");
}

sealed record Add(string Title);
sealed record Remove(string Title);
sealed record ListAll;
sealed record Clear;
sealed record Unknown(string Text, string Reason);

union Command(Add, Remove, ListAll, Clear, Unknown)
{
    public static Command Parse(string line)
    {
        string trimmed = line.Trim();
        int space = trimmed.IndexOf(' ');
        string verb = space < 0 ? trimmed : trimmed[..space];
        string argument = space < 0 ? "" : trimmed[(space + 1)..].Trim();
        return verb switch
        {
            "" => new Unknown(line, "empty line"),
            "add" when argument.Length > 0 => new Add(argument),
            "remove" when argument.Length > 0 => new Remove(argument),
            "list" when argument.Length == 0 => new ListAll(),
            "clear" when argument.Length == 0 => new Clear(),
            "add" or "remove" or "list" or "clear" => new Unknown(line, "wrong arguments"),
            _ => new Unknown(line, $"unknown verb '{verb}'"),
        };
    }
}

sealed class ReadingList
{
    private readonly string[] titles;
    private int count;

    public ReadingList(int capacity) => titles = new string[capacity];

    public string Execute(Command command) => command switch
    {
        Add add => AddTitle(add.Title),
        Remove remove => RemoveTitle(remove.Title),
        ListAll => count == 0 ? "(empty)" : string.Join(", ", titles, 0, count),
        Clear => ClearAll(),
        Unknown unknown => $"error: {unknown.Reason}",
    };

    private string AddTitle(string title)
    {
        if (IndexOf(title) >= 0) return $"\"{title}\" is already on the list";
        if (count == titles.Length) return $"the list is full ({titles.Length} titles)";
        titles[count++] = title;
        return $"added \"{title}\" ({count} on the list)";
    }

    private string RemoveTitle(string title)
    {
        int index = IndexOf(title);
        if (index < 0) return $"\"{title}\" is not on the list";
        Array.Copy(titles, index + 1, titles, index, count - index - 1);
        count--;
        return $"removed \"{title}\"";
    }

    private string ClearAll()
    {
        int removed = count;
        count = 0;
        return $"removed {removed} titles";
    }

    private int IndexOf(string title)
    {
        for (int i = 0; i < count; i++)
        {
            if (titles[i] == title) return i;
        }
        return -1;
    }
}

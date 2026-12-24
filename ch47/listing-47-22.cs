// Listing 47.22: an attribute of our own
using System.Reflection;

foreach (MethodInfo method in typeof(Desk).GetMethods())
{
    CommandAttribute? command = method.GetCustomAttribute<CommandAttribute>();
    if (command is not null)
    {
        Console.WriteLine($"{command.Word,-8} {command.Help}{(command.OnlyForStaff ? " (staff only)" : "")} -> {method.Name}");
    }
}

// The attribute does nothing by itself: this call works like any other
new Desk().WriteOff("Kim");

[AttributeUsage(AttributeTargets.Method)]
sealed class CommandAttribute(string word, string help) : Attribute
{
    public string Word { get; } = word;
    public string Help { get; } = help;
    public bool OnlyForStaff { get; set; }
}

class Desk
{
    [Command("lend", "gives a book to a reader")]
    public void Lend(string title) => Console.WriteLine($"lent: {title}");

    [Command("return", "takes a book back")]
    public void Return(string title) => Console.WriteLine($"returned: {title}");

    [Command("remove", "takes a book out of the catalog", OnlyForStaff = true)]
    public void WriteOff(string title) => Console.WriteLine($"written off: {title}");

    public void Clean() => Console.WriteLine("cleaned");
}

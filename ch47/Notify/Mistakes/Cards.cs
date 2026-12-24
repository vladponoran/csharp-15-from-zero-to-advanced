using System.ComponentModel;
using Notify;

namespace Mistakes;

public sealed partial class Card : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    [Notify]
    public string Owner { get; set; } = "";                    // the word partial is missing

    [Notify]
    public partial int Number { get; }                         // nothing can be set

    [Notify]
    public partial int Limit { get; private set; }

    [Notify("Fee")]
    public partial decimal Fee { get; set; }                   // the attribute has no such constructor
}

public sealed partial class Shelf
{
    [Notify]
    public partial int Places { get; set; }                    // the class has no event
}

public static class Program { public static void Main() { } }

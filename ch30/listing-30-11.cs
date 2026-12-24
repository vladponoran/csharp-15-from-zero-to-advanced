// Listing 30.11: ObservableCollection<T> and ReadOnlyObservableCollection<T>
using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

var queue = new ObservableCollection<string> { "Dune", "Emma" };
queue.CollectionChanged += (sender, e) =>
    Console.WriteLine($"{e.Action,-8} new: {Show(e.NewItems),-12} at {e.NewStartingIndex,2}   old: {Show(e.OldItems),-8} at {e.OldStartingIndex,2}");
((INotifyPropertyChanged)queue).PropertyChanged += (sender, e) => Console.Write($"[{e.PropertyName}] ");

queue.Add("Walden");
queue.Insert(0, "Ulysses");
queue[1] = "Dune Messiah";
queue.Move(0, 3);
queue.Remove("Emma");
Console.WriteLine($"now: {string.Join(", ", queue)}");
queue.Clear();

var shelf = new ObservableCollection<string> { "Persuasion" };
var view = new ReadOnlyObservableCollection<string>(shelf);    // a read-only window onto shelf
// view.CollectionChanged += ...;  CS0122: the event is protected here
((INotifyCollectionChanged)view).CollectionChanged += (sender, e) =>
    Console.WriteLine($"view saw {e.Action} of {Show(e.NewItems)}; it now has {view.Count} items");
shelf.Add("Emma");

var guarded = new ObservableCollection<int> { 1 };
guarded.CollectionChanged += (sender, e) => Console.WriteLine($"listener 1 sees {e.Action}");
guarded.CollectionChanged += (sender, e) =>
{
    try
    {
        guarded.Add(99);                                       // a change during the notification
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"listener 2: {ex.Message}");
    }
};
guarded.Add(2);
Console.WriteLine($"guarded: {string.Join(", ", guarded)}");

static string Show(IList? items)                               // NewItems and OldItems are non-generic lists
{
    if (items is null)
    {
        return "-";
    }
    List<string> texts = [];
    foreach (object? item in items)
    {
        texts.Add($"{item}");
    }
    return string.Join("|", texts);
}

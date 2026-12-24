// Listing 16.22: array covariance and params object[]
Item[] items = [new Item("Dune"), new Item("Emma")];
string[] words = ["red", "green"];

Report.Show(items);                                 // the Item[] itself becomes the params array
Report.Show(items, items);                          // two arguments: a new object[] with two elements
Report.Show((object)items);                         // one argument: the array as a single object
Report.Show("red", "green");                        // two strings: a new object[]
Report.Show(words);                                 // a string[] is an object[] as well

Console.WriteLine("{0} and {1}", words);            // the same rule in a .NET method
Console.WriteLine(string.Format("first: {0}", items));  // only items[0] is used

class Report
{
    public static void Show(params object[] values) =>
        Console.WriteLine($"{values.Length} value(s), array type {values.GetType().Name}, first element {values[0].GetType().Name}");
}

class Item
{
    public Item(string title) => Title = title;
    public string Title { get; }
}

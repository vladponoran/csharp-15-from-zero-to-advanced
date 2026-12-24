// Listing 30.2: an event allows only += and -= outside its class (build only)
var kettle = new Kettle();
kettle.Boiled += t => Console.WriteLine(t);        // allowed
kettle.Boiled -= Show;                             // allowed
kettle.Boiled = t => Console.WriteLine(t);         // CS0070: replacing the list
kettle.Boiled(20);                                 // CS0070: raising it from outside
Action<int>? copy = kettle.Boiled;                 // CS0070: reading the delegate
kettle.Ticked(1);                                  // CS0079: an event with accessors, even inside the class

static void Show(int t) => Console.WriteLine(t);

sealed class Kettle
{
    public event Action<int>? Boiled;              // a field-like event

    public event Action<int> Ticked                // an event with accessors written by hand
    {
        add { }
        remove { }
    }

    public void Heat()
    {
        Boiled?.Invoke(100);                       // inside the class: the delegate itself
        Ticked(100);                               // CS0079 here as well
    }
}

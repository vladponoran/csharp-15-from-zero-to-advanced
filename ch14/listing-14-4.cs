// Listing 14.4: what the compiler refuses when properties are used
Order order = new Order();
order.Number = "B-1";                               // CS0200: no set accessor
string text = order.Note;                           // CS0154: no get accessor
order.LineCount = 5;                                // CS0272: the set accessor is private
Increment(ref order.Discount);                      // CS0206: a property is not a variable
Console.WriteLine(text);

static void Increment(ref int value) => value++;

class Order
{
    private string note = "";
    private int lineCount;
    private int discount;

    public string Number => "A-1";
    public string Note { set => note = value; }
    public int LineCount { get => lineCount; private set => lineCount = value; }
    public int Discount { get => discount; set => discount = value; }
    public int NoteLength() => note.Length;
}

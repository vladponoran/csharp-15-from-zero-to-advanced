// Listing 21.1: four ways to ask whether two values are equal
Card a = new Card("C-17");
Card b = new Card("C-17");
Card alias = a;
Show("two cards, same number", a, b);
Show("a card and its alias", a, alias);

string literal1 = "Dune";
string literal2 = "Dune";
string built = new string(['D', 'u', 'n', 'e']);
Show("two literals", literal1, literal2);
Show("a literal and a built string", literal1, built);
Console.WriteLine($"  string ==: {literal1 == built}, through object: {(object)literal1 == (object)built}");
Console.WriteLine($"  after Intern: {object.ReferenceEquals(literal1, string.Intern(built))}");

int x = 42;
int y = 42;
Console.WriteLine($"int ==: {x == y}, x.Equals(y): {x.Equals(y)}");
object boxedX = x;
object boxedY = y;
Show("two boxed ints", boxedX, boxedY);
Console.WriteLine($"  int.Equals(long 42): {x.Equals(42L)}, 42 == 42L: {x == 42L}");

static void Show(string label, object? left, object? right)
{
    Console.WriteLine(label);
    Console.WriteLine($"  ReferenceEquals: {object.ReferenceEquals(left, right)}");
    Console.WriteLine($"  == on object:    {left == right}");
    Console.WriteLine($"  left.Equals:     {left?.Equals(right)}");
    Console.WriteLine($"  object.Equals:   {object.Equals(left, right)}");
}

class Card(string number)
{
    public string Number { get; } = number;
}

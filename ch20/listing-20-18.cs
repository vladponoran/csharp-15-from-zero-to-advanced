// Listing 20.18: tuple literals, tuple types, elements and names
(int, string) pair = (1, "one");
Console.WriteLine($"{pair}  Item1 = {pair.Item1}, Item2 = {pair.Item2}");

(string Name, int Year) book = ("Dune", 1965);
Console.WriteLine($"{book.Name} ({book.Year}), still Item1: {book.Item1}");

var point = (X: 3, Y: 4);                         // names in the literal
Console.WriteLine($"point.X = {point.X}, point.Y = {point.Y}");

int count = 7;
string label = "items";
var inferred = (count, label);                    // names taken from the variables
Console.WriteLine($"inferred.count = {inferred.count}, inferred.label = {inferred.label}");

book.Year = 1984;                                 // tuples are mutable
book.Name += "!";
Console.WriteLine(book);

(string Title, int Published) other = book;       // names do not matter for assignment
Console.WriteLine($"{other.Title}, {other.Published}");

(long, double) widened = (1, 2);                  // each element converts on its own
Console.WriteLine(widened);

var nine = (1, 2, 3, 4, 5, 6, 7, 8, 9);
Console.WriteLine($"{nine}  Item9 = {nine.Item9}, Rest = {nine.Rest}");

Console.WriteLine($"type: {pair.GetType()}");
Console.WriteLine($"default: {default((int, string))}");

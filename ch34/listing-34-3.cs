// Listing 34.3: type and constant patterns that the compiler refuses or questions (build only)
string title = "Dune";
int copies = 3;
int limit = 5;
byte shelf = 4;
object anything = copies;

// Type tests that can never, or always, succeed: warnings for the old 'is Type' form
Console.WriteLine(title is int);
Console.WriteLine(copies is int);

// The same tests written as patterns with a variable are errors or warnings of their own
Console.WriteLine(title is int number);
Console.WriteLine(copies is int and > 0 or <= 0);

// A constant pattern needs a constant, of a type that converts to the input's type
Console.WriteLine(copies is limit);
Console.WriteLine(copies is "three");
Console.WriteLine(copies is 2.5);
Console.WriteLine(shelf is 300);
Console.WriteLine(copies is null);

// Nullable types are not allowed in a pattern: name the underlying type
Console.WriteLine(anything is int? maybe);

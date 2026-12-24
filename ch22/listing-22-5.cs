// Listing 22.5: what can be a case type
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

IntOrString number = 42;
IntOrString text = "forty-two";
Console.WriteLine($"{number.Value} is an {number.Value?.GetType().Name}");
Console.WriteLine($"{text.Value} is a {text.Value?.GetType().Name}");

Reading celsius = new Celsius(21.5);
Reading raw = 3.7;
Reading series = new double[] { 20.5, 21.0 };
Reading none = (int?)null;
Console.WriteLine($"{celsius.Value}, {raw.Value}, {series.Value?.GetType().Name}");
Console.WriteLine($"from a null int?: {none.Value ?? "null"}");

Contact byMail = new Email("ana@example.com");
Contact byLabel = new Label("front desk");
Console.WriteLine($"{byMail.Value}, {byLabel.Value}");

Anything anyText = "text";                       // only object accepts a string
Anything anyNumber = 5;                          // int: the exact match wins over object
Console.WriteLine($"Anything: {anyText.Value?.GetType().Name}, {anyNumber.Value?.GetType().Name}");
Wrapper only = new Label("a single case");
Console.WriteLine($"Wrapper: {only.Value}");
IntOrNullable plain = 5;                         // the int constructor
IntOrNullable fromNullable = (int?)7;            // the int? constructor
Console.WriteLine($"IntOrNullable: {plain.Value?.GetType().Name}, {fromNullable.Value?.GetType().Name}");

union IntOrString(int, string);                  // a value type and a class
union Reading(Celsius, double, double[], int?);  // a struct, an array, a nullable int
union Contact(IAddress, Label);                  // an interface and a class
union Anything(object, int);                     // object accepts every value
union Wrapper(Label);                            // a single case type
union IntOrNullable(int, int?);                  // a value type and its nullable form

readonly record struct Celsius(double Degrees);
interface IAddress { string Text { get; } }
record class Email(string Text) : IAddress;
record class Label(string Text);

// Listing 16.5: base classes that the compiler refuses
class Item { }
class Person { }
internal class Base { }

class Loan : Item, Person { }                       // CS1721: only one base class
class Chicken : Egg { }                             // CS0146: a circle of base classes
class Egg : Chicken { }
class Choice : Enum { }                             // CS0644: special classes of .NET
public class Visible : Base { }                     // CS0060: the base is less accessible
class Magazine : Item("Monthly") { }                // CS9343: arguments without a primary constructor

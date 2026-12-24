// Listing 16.20: conversions that the compiler refuses or questions
Book book = new Book();
Item item = book;
string text = "Dune";
int number = 42;

Dvd dvd = (Dvd)book;                                // CS0030: a Book can never be a Dvd
string title = (string)item;                        // CS0030: Item and string are unrelated
Dvd? maybe = book as Dvd;                           // CS0039: the same with as
string? numberText = number as string;              // CS0039
int? count = item as int;                           // CS0077: as needs a type that can be null
bool isDvd = book is Dvd;                           // CS0184 (warning): always false
bool isItem = text is Item;                         // CS0184 (warning): always false
if (book is Dvd d) { }                              // CS8121: the pattern can never match
item.Pages = 10;                                    // CS1061: Item has no Pages

class Item { }
class Book : Item { public int Pages { get; set; } }
class Dvd : Item { }

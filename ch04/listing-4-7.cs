// Listing 4.7: declaring and initializing variables
int count = 3;                    // explicit type, initialized
string title;                     // declared, not yet assigned
title = "Clean Code";             // assigned later

var price = 39.99m;               // the compiler infers decimal
var pages = 464;                  // int
var isbn = "978-0132350884";      // string
var tags = new string[] { "craft", "classic" };   // string[]

DateTime published = new(2008, 8, 1);   // target-typed new: the type is on the left

int x = 1, y = 2, z = 3;          // several variables in one declaration

Console.WriteLine($"{count} copies of {title}, published in {published.Year}");
Console.WriteLine($"{nameof(price)} is {price.GetType().Name}, {nameof(pages)} is {pages.GetType().Name}, {nameof(isbn)} is {isbn.GetType().Name}");
Console.WriteLine($"{nameof(tags)} is {tags.GetType().Name} with {tags.Length} items");
Console.WriteLine($"x + y + z = {x + y + z}");

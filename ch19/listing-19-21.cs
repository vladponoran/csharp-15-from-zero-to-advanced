// Listing 19.21: what the compiler refuses in enum declarations
Console.WriteLine(Grade.A);

enum Grade : char { A, B }                    // char is not an allowed underlying type

enum Size : byte { Small = 200, Large = 255, Huge }   // 256 does not fit in a byte

enum Loop { First = Second, Second = First }  // a circular definition

enum Label { Name = "x" }                     // values must be integer constants

enum Twice { One, One }                       // names must be unique

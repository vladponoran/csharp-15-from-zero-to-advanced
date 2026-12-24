// Listing 19.22: conversions and operators that enums do not allow
Priority p = 1;                               // only the constant 0 converts implicitly
int n = Priority.High;                        // enum to int needs a cast
bool same = Priority.Low == Weekday.Monday;   // two different enum types
Priority sum = Priority.Low + Priority.High;  // enum + enum is not defined
Priority twice = Priority.High * 2;           // no multiplication
Console.WriteLine($"{p} {n} {same} {sum} {twice}");

enum Priority { Low = 1, Normal, High }

enum Weekday { Monday = 1, Tuesday }

using App;

var reader = new Reader { FirstName = "Ana", LastName = "Pop" };
reader.PropertyChanged += (_, e) => Console.WriteLine($"  {e.PropertyName}");

Console.WriteLine("a new last name:");
reader.LastName = "Ionescu";
Console.WriteLine("a loan:");
reader.Loans = 1;
Console.WriteLine($"{reader.FullName}, {reader.Initials}");

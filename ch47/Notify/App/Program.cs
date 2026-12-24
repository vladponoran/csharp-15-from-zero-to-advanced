using App;

var reader = new Reader { Name = "Ana" };
reader.PropertyChanged += (_, e) => Console.WriteLine($"{e.PropertyName} has changed");

reader.Loans = 1;
reader.Loans = 1;                                              // the same value: silence
reader.Name = "Ana Maria";
reader.LastVisit = new DateOnly(2027, 3, 26);
Console.WriteLine($"{reader.Name}, {reader.Loans} loan, last seen on {reader.LastVisit:yyyy-MM-dd}");

// Listing 14.22: object initializers: order of execution, nested objects, and atomic assignment
Person ana = new Person("Ana")
{
    Age = 34,
    Email = "ana@example.com",
    Home = new Address { City = "Iasi", Street = "Lapusneanu 10" },  // a new Address object
};
Console.WriteLine(ana.Describe());

Person bogdan = new Person("Bogdan")
{
    Work = { City = "Cluj", Street = "Memorandumului 2" },            // fills the existing Work
};
Console.WriteLine(bogdan.Describe());

try
{
    Person carmen = new Person("Carmen") { Home = { City = "Brasov" } };   // Home is null
}
catch (NullReferenceException)
{
    Console.WriteLine("nested initializer on a null property: NullReferenceException");
}

Person current = ana;
try
{
    current = new Person("Dan") { Age = 40, Email = "not an address" };
}
catch (ArgumentException e)
{
    Console.WriteLine($"refused: {e.Message}");
}
Console.WriteLine($"current is still {current.Name}");

class Address
{
    public string City { get; set; } = "";
    public string Street { get; set; } = "";
}

class Person
{
    public Person(string name)
    {
        Console.WriteLine($"  constructor: {name}");
        Name = name;
    }

    public string Name { get; }

    public int Age
    {
        get;
        set
        {
            Console.WriteLine($"  set Age = {value}");
            field = value;
        }
    }

    public string Email
    {
        get;
        set
        {
            Console.WriteLine($"  set Email = {value}");
            if (!value.Contains('@'))
            {
                throw new ArgumentException($"'{value}' is not an email address.", nameof(value));
            }
            field = value;
        }
    } = "";

    public Address? Home { get; set; }
    public Address Work { get; } = new Address();   // get-only, but its object can be filled

    public string Describe() =>
        $"{Name}, {Age}, {Email}, home: {Home?.City ?? "-"}, work: {(Work.City == "" ? "-" : Work.City)}";
}

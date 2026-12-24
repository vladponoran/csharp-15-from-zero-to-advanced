// Listing 13.15: objects that refer to other objects, and null references in fields
Address home = new Address("Iasi", "Str. Lapusneanu 10");
Person ana = new Person("Ana", home);
Person bogdan = new Person("Bogdan", home);         // both people share one Address object
Person carmen = new Person("Carmen", null);         // no address yet

Console.WriteLine(ana.Describe());
Console.WriteLine(bogdan.Describe());
Console.WriteLine(carmen.Describe());

home.City = "Cluj";                                 // one change, visible through both people
Console.WriteLine($"after the move: {ana.Describe()} / {bogdan.Describe()}");

carmen.Home?.City = "Brasov";                       // null-conditional assignment: nothing happens
Console.WriteLine($"carmen.Home is still null: {carmen.Home is null}");
ana.Home?.City = "Timisoara";                       // Ana has an address: the assignment runs
Console.WriteLine($"bogdan's city changed too: {bogdan.Home?.City}");

class Address
{
    public string City;
    public string Street;

    public Address(string city, string street)
    {
        City = city;
        Street = street;
    }
}

class Person
{
    public string Name;
    public Address? Home;                           // may be null: the compiler checks every use

    public Person(string name, Address? home)
    {
        Name = name;
        Home = home;
    }

    public string Describe() => $"{Name} lives in {Home?.City ?? "(unknown)"}";
}

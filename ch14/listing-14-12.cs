// Listing 14.12: what the compiler refuses with init and required
Customer a = new Customer { Name = "Ana" };         // CS9035: Email is missing
a.Name = "Anna";                                    // CS8852: init-only after creation
Customer b = new Customer();                        // CS9035, twice
Console.WriteLine($"{a.Name} {b.Name}");

class Customer
{
    public required string Name { get; init; }
    public required string Email { get; init; }

    public void Rename(string name)
    {
        Name = name;                                // CS8852: a method is not a constructor
    }
}

class Draft
{
    public string Title { get; set; }               // CS8618: non-nullable, never set
}

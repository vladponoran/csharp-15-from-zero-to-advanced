// Listing 14.11: required members, and a constructor that sets them
using System.Diagnostics.CodeAnalysis;

Customer ana = new Customer { Name = "Ana", Email = "ana@example.com" };
Customer bogdan = new Customer { Name = "Bogdan", Email = "bogdan@example.com", Phone = "0740 000 000" };
Customer carmen = new Customer("Carmen", "carmen@example.com");     // no initializer needed

Customer[] all = [ana, bogdan, carmen];
foreach (Customer c in all)
{
    Console.WriteLine(c.Describe());
}

bogdan.Email = "b@example.com";                     // required does not mean read-only
Console.WriteLine(bogdan.Describe());

class Customer
{
    public Customer()
    {
    }

    [SetsRequiredMembers]                           // promises that this constructor sets them all
    public Customer(string name, string email)
    {
        Name = name;
        Email = email;
    }

    public required string Name { get; init; }      // must be set when the object is created
    public required string Email { get; set; }      // required, and changeable later
    public string? Phone { get; set; }              // optional

    public string Describe() => $"{Name} <{Email}> phone: {Phone ?? "-"}";
}

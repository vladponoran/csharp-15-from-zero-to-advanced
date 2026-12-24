// Listing 14.3: declarations that look alike: a property with =>, and a field with =
Basket basket = new Basket();

basket.Fresh[0] = "apple";                          // a new array, changed and discarded
basket.Kept[0] = "apple";                           // the object's own array, kept
basket.Field[0] = "apple";                          // a public field: the same array every time

Console.WriteLine($"Fresh[0]: {basket.Fresh[0] ?? "null"}, same array twice: {object.ReferenceEquals(basket.Fresh, basket.Fresh)}");
Console.WriteLine($"Kept[0]:  {basket.Kept[0] ?? "null"}, same array twice: {object.ReferenceEquals(basket.Kept, basket.Kept)}");
Console.WriteLine($"Field[0]: {basket.Field[0] ?? "null"}, same array twice: {object.ReferenceEquals(basket.Field, basket.Field)}");

class Basket
{
    private readonly string?[] kept = new string?[3];

    public string?[] Fresh => new string?[3];        // a get accessor: new array on every read
    public string?[] Kept => kept;                   // a get accessor: returns the same array
    public string?[] Field = new string?[3];         // a field: initialized once per object
}

// Listing 17.13: A private member hides only inside its own class
Book book = new Book();
Console.WriteLine($"From outside:  book.Code() = {book.Code()}");
Console.WriteLine($"From inside:   {book.Report()}");

class Item
{
    public string Code() => "I-100";
}

class Book : Item
{
    // Hides Item.Code only for code inside Book; elsewhere Item.Code is still visible
    private new string Code() => "B-200";

    public string Report() => $"Code() = {Code()}, base.Code() = {base.Code()}";
}

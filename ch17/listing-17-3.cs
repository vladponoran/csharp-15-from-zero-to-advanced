// Listing 17.3: An override is not a new method of the derived class
Book book = new Book();
Item sameBook = book;

book.Find(5);            // Book.Find(object) wins, although Find(int) matches exactly
sameBook.Find(5);        // through Item: Find(int), dispatched to Book's override
book.Find(id: 5);        // only Find(int id) has a parameter named id

class Item
{
    public virtual void Find(int id) => Console.WriteLine($"  Item.Find(int {id})");
}

class Book : Item
{
    public override void Find(int id) => Console.WriteLine($"  Book.Find(int {id}), the override");

    public void Find(object key) => Console.WriteLine($"  Book.Find(object {key})");
}

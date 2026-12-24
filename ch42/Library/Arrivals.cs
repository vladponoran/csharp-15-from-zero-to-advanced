using System.Runtime.CompilerServices;

namespace Library;

// A supplier that announces its deliveries one by one, with a wait before each: an asynchronous sequence.
public sealed class Supplier(IEnumerable<Book> shipment, int millisecondsPerBook)
{
    public async IAsyncEnumerable<Book> DeliverAsync([EnumeratorCancellation] CancellationToken token = default)
    {
        foreach (Book book in shipment)
        {
            await Task.Delay(millisecondsPerBook, token);
            yield return book;
        }
    }
}

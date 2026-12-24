namespace Orders;

public sealed record Order(int Number, string Title, decimal Price);

// What the desk needs from the world, in the words of the desk. It belongs to this project.
public interface IOrderListener
{
    void Accepted(Order order);
}

public sealed class OrderDesk(IOrderListener listener)
{
    private int last;

    public Order Accept(string title, decimal price)
    {
        var order = new Order(++last, title, price);
        listener.Accepted(order);
        return order;
    }
}

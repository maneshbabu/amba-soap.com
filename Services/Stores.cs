using AmbaSoap.Models;

namespace AmbaSoap.Services;

public interface IOrderStore
{
    Order Save(Order order);
    Order? Find(string orderNumber);
}

/// <summary>Keeps placed orders in memory. Data is lost when the app restarts (by design: no database).</summary>
public class OrderStore : IOrderStore
{
    private readonly List<Order> _orders = new();
    private readonly object _lock = new();
    private int _counter = 1000;

    public Order Save(Order order)
    {
        lock (_lock)
        {
            _counter++;
            order.OrderNumber = $"AMBA-{DateTime.Now:yyyyMMdd}-{_counter}";
            order.PlacedOn = DateTime.Now;
            _orders.Add(order);
            return order;
        }
    }

    public Order? Find(string orderNumber)
    {
        lock (_lock)
        {
            return _orders.FirstOrDefault(o => o.OrderNumber == orderNumber);
        }
    }
}

public interface IMessageStore
{
    void Add(ContactMessage message);
    int Count { get; }
}

/// <summary>Keeps contact-form messages in memory.</summary>
public class MessageStore : IMessageStore
{
    private readonly List<ContactMessage> _messages = new();
    private readonly object _lock = new();

    public void Add(ContactMessage message)
    {
        lock (_lock) { _messages.Add(message); }
    }

    public int Count
    {
        get { lock (_lock) { return _messages.Count; } }
    }
}

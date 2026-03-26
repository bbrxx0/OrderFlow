using OrderFlow.Console.Models;

namespace OrderFlow.Console.Services;

public class OrderProcessor
{
    private readonly List<Order> _orders;

    public OrderProcessor(List<Order> orders)
    {
        _orders = orders;
    }

    // --- Predicate<Order>: filtrowanie ---

    public List<Order> Filter(Predicate<Order> predicate) =>
        _orders.Where(o => predicate(o)).ToList();

    public static readonly Predicate<Order> IsCompleted = o => o.Status == OrderStatus.Completed;
    public static readonly Predicate<Order> IsHighValue = o => o.TotalAmount > 1000m;
    public static readonly Predicate<Order> BelongsToVip = o => o.Customer.IsVip;

    // --- Action<Order>: wykonanie akcji na zamówieniach ---

    public void ForEach(Action<Order> action)
    {
        foreach (var order in _orders)
        {
            action(order);
        }
    }

    public static readonly Action<Order> PrintSummary = o =>
        System.Console.WriteLine($"  #{o.Id} | {o.Customer.Name} | {o.Status} | {o.TotalAmount} zl");

    public static readonly Action<Order> MarkAsProcessing = o =>
    {
        if (o.Status == OrderStatus.New)
        {
            o.Status = OrderStatus.Processing;
        }
    };

    // --- Func<Order, T>: generyczna projekcja zamówień na dowolny typ ---

    public List<T> Project<T>(Func<Order, T> selector) =>
        _orders.Select(selector).ToList();

    // --- Agregacja: Func<IEnumerable<Order>, decimal> ---

    public decimal Aggregate(Func<IEnumerable<Order>, decimal> aggregator) =>
        aggregator(_orders);

    public static readonly Func<IEnumerable<Order>, decimal> SumTotal =
        orders => orders.Sum(o => o.TotalAmount);

    public static readonly Func<IEnumerable<Order>, decimal> AverageTotal =
        orders => orders.Any() ? orders.Average(o => o.TotalAmount) : 0m;

    public static readonly Func<IEnumerable<Order>, decimal> MaxTotal =
        orders => orders.Any() ? orders.Max(o => o.TotalAmount) : 0m;

    // --- Łańcuch: filtruj -> sortuj -> top N -> wypisz (Predicate + Func + Action w jednym flow) ---

    public void ShowTopN(Predicate<Order> filter, Func<Order, decimal> sortKey, int n, Action<Order> action)
    {
        _orders
            .Where(o => filter(o))
            .OrderByDescending(sortKey)
            .Take(n)
            .ToList()
            .ForEach(o => action(o));
    }
}

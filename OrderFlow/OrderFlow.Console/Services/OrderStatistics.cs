using System.Collections.Concurrent;
using OrderFlow.Console.Models;

namespace OrderFlow.Console.Services;

// Wersja bezpieczna watkowo: Interlocked dla licznika, lock dla revenue/bledow,
// ConcurrentDictionary dla statystyk per status.
public class OrderStatistics
{
    private int _totalProcessed;
    private decimal _totalRevenue;
    private readonly object _revenueLock = new();
    private readonly object _errorsLock = new();
    private readonly ConcurrentDictionary<OrderStatus, int> _ordersPerStatus = new();
    private readonly List<string> _processingErrors = new();

    public int TotalProcessed => _totalProcessed;
    public decimal TotalRevenue => _totalRevenue;
    public IReadOnlyDictionary<OrderStatus, int> OrdersPerStatus => _ordersPerStatus;
    public IReadOnlyList<string> ProcessingErrors => _processingErrors;

    public void Record(Order order, List<string> validationErrors)
    {
        Interlocked.Increment(ref _totalProcessed);

        lock (_revenueLock)
        {
            _totalRevenue += order.TotalAmount;
        }

        _ordersPerStatus.AddOrUpdate(order.Status, 1, (_, count) => count + 1);

        if (validationErrors.Count > 0)
        {
            lock (_errorsLock)
            {
                _processingErrors.AddRange(validationErrors);
            }
        }
    }
}

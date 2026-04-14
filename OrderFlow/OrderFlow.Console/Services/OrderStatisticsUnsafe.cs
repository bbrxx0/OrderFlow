using OrderFlow.Console.Models;

namespace OrderFlow.Console.Services;

// CELOWO bez synchronizacji - demonstracja problemu race condition przy Parallel.ForEach.
// int++/decimal+= nie sa atomowe, a Dictionary nie jest thread-safe pod wspolbieznymi zapisami.
public class OrderStatisticsUnsafe
{
    public int TotalProcessed;
    public decimal TotalRevenue;
    public Dictionary<OrderStatus, int> OrdersPerStatus = new();
    public List<string> ProcessingErrors = new();

    public void Record(Order order, List<string> validationErrors)
    {
        TotalProcessed++;
        TotalRevenue += order.TotalAmount;

        if (OrdersPerStatus.ContainsKey(order.Status))
        {
            OrdersPerStatus[order.Status]++;
        }
        else
        {
            OrdersPerStatus[order.Status] = 1;
        }

        if (validationErrors.Count > 0)
        {
            ProcessingErrors.AddRange(validationErrors);
        }
    }
}

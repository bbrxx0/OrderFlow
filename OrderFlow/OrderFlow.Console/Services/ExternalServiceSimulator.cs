using System.Diagnostics;
using OrderFlow.Console.Models;

namespace OrderFlow.Console.Services;

public class ExternalServiceSimulator
{
    // Random.Shared (.NET 6+) jest thread-safe, wiec mozna go bezpiecznie wywolywac
    // rownolegle z wielu zadan bez tworzenia osobnej instancji Random per watek.

    public async Task<bool> CheckInventoryAsync(Product product)
    {
        await Task.Delay(Random.Shared.Next(500, 1501));
        return true; // w symulacji zawsze jest na stanie
    }

    public async Task<bool> ValidatePaymentAsync(Order order)
    {
        await Task.Delay(Random.Shared.Next(1000, 2001));
        return true; // w symulacji platnosc zawsze przechodzi
    }

    public async Task<decimal> CalculateShippingAsync(Order order)
    {
        await Task.Delay(Random.Shared.Next(300, 801));
        return order.TotalAmount >= 1000m ? 0m : 25m; // darmowa wysylka od 1000 zl
    }

    // Wywoluje wszystkie trzy serwisy rownolegle (Task.WhenAll) i mierzy czas wykonania.
    public async Task ProcessOrderAsync(Order order)
    {
        var stopwatch = Stopwatch.StartNew();

        var inventoryTask = CheckInventoryAsync(order.Items.First().Product);
        var paymentTask = ValidatePaymentAsync(order);
        var shippingTask = CalculateShippingAsync(order);

        await Task.WhenAll(inventoryTask, paymentTask, shippingTask);

        stopwatch.Stop();
        System.Console.WriteLine(
            $"  Zamowienie #{order.Id}: magazyn={inventoryTask.Result}, platnosc={paymentTask.Result}, " +
            $"wysylka={shippingTask.Result} zl -> {stopwatch.ElapsedMilliseconds} ms");
    }

    // Przetwarza wiele zamowien rownolegle, ograniczajac rownoleglosc do max 3 jednoczesnych (SemaphoreSlim).
    public async Task ProcessMultipleOrdersAsync(List<Order> orders)
    {
        using var semaphore = new SemaphoreSlim(3);
        var processedCount = 0;

        var tasks = orders.Select(async order =>
        {
            await semaphore.WaitAsync();
            try
            {
                await ProcessOrderAsync(order);
            }
            finally
            {
                var current = Interlocked.Increment(ref processedCount);
                System.Console.WriteLine($"  Przetworzono {current}/{orders.Count} zamowien");
                semaphore.Release();
            }
        });

        await Task.WhenAll(tasks);
    }
}

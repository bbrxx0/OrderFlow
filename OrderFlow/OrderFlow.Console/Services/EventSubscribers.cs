using OrderFlow.Console.Events;
using OrderFlow.Console.Models;

namespace OrderFlow.Console.Services;

// Subskrybent 1: logger konsolowy - wypisuje kazda zmiane statusu i wynik walidacji.
public class ConsoleLoggerSubscriber
{
    public void OnStatusChanged(object? sender, OrderStatusChangedEventArgs e)
    {
        System.Console.WriteLine($"  [LOG] #{e.Order.Id}: {e.OldStatus} -> {e.NewStatus} ({e.Timestamp:HH:mm:ss.fff})");
    }

    public void OnValidationCompleted(object? sender, OrderValidationEventArgs e)
    {
        if (e.IsValid)
        {
            System.Console.WriteLine($"  [LOG] #{e.Order.Id}: walidacja OK");
        }
        else
        {
            System.Console.WriteLine($"  [LOG] #{e.Order.Id}: walidacja NIEUDANA ({e.Errors.Count} bledow)");
        }
    }
}

// Subskrybent 2: symulacja powiadomienia email - reaguje na zakonczenie lub anulowanie zamowienia.
public class EmailNotifierSubscriber
{
    public void OnStatusChanged(object? sender, OrderStatusChangedEventArgs e)
    {
        switch (e.NewStatus)
        {
            case OrderStatus.Completed:
                System.Console.WriteLine($"  [EMAIL] Wysylam potwierdzenie realizacji zamowienia #{e.Order.Id} do {e.Order.Customer.Name}.");
                break;
            case OrderStatus.Cancelled:
                System.Console.WriteLine($"  [EMAIL] Wysylam informacje o anulowaniu zamowienia #{e.Order.Id} do {e.Order.Customer.Name}.");
                break;
        }
    }
}

// Subskrybent 3: aktualizacja statystyk - zlicza przejscia statusow i bledy walidacji.
public class StatsSubscriber
{
    private readonly Dictionary<OrderStatus, int> _statusCounts = new();
    private int _validationFailures;

    public void OnStatusChanged(object? sender, OrderStatusChangedEventArgs e)
    {
        _statusCounts.TryGetValue(e.NewStatus, out var count);
        _statusCounts[e.NewStatus] = count + 1;
    }

    public void OnValidationCompleted(object? sender, OrderValidationEventArgs e)
    {
        if (!e.IsValid)
        {
            _validationFailures++;
        }
    }

    public void PrintSummary()
    {
        System.Console.WriteLine("  [STATS] Podsumowanie przejsc statusow:");
        foreach (var (status, count) in _statusCounts)
        {
            System.Console.WriteLine($"    {status}: {count}");
        }
        System.Console.WriteLine($"  [STATS] Nieudanych walidacji: {_validationFailures}");
    }
}

using OrderFlow.Console.Events;
using OrderFlow.Console.Models;

namespace OrderFlow.Console.Services;

public class OrderPipeline
{
    public event EventHandler<OrderStatusChangedEventArgs>? StatusChanged;
    public event EventHandler<OrderValidationEventArgs>? ValidationCompleted;

    // Przeprowadza zamowienie przez pelny cykl: walidacja, a nastepnie
    // New -> Validated -> Processing -> Completed (albo Cancelled, gdy walidacja nie przejdzie).
    public void ProcessOrder(Order order)
    {
        var errors = OrderValidator.ValidateAll(order);
        var isValid = errors.Count == 0;
        OnValidationCompleted(new OrderValidationEventArgs(order, isValid, errors));

        if (!isValid)
        {
            ChangeStatus(order, OrderStatus.Cancelled);
            return;
        }

        ChangeStatus(order, OrderStatus.Validated);
        ChangeStatus(order, OrderStatus.Processing);
        ChangeStatus(order, OrderStatus.Completed);
    }

    // Async wrapper na potrzeby InboxWatchera (Lab3) - przetwarzanie wyzwolone przez FileSystemWatcher
    // dzieje sie w asynchronicznym kontekscie, wiec pipeline potrzebuje wejscia zwracajacego Task.
    public Task ProcessOrderAsync(Order order)
    {
        ProcessOrder(order);
        return Task.CompletedTask;
    }

    private void ChangeStatus(Order order, OrderStatus newStatus)
    {
        var oldStatus = order.Status;
        order.Status = newStatus;
        OnStatusChanged(new OrderStatusChangedEventArgs(order, oldStatus, newStatus, DateTime.Now));
    }

    protected virtual void OnStatusChanged(OrderStatusChangedEventArgs e) => StatusChanged?.Invoke(this, e);

    protected virtual void OnValidationCompleted(OrderValidationEventArgs e) => ValidationCompleted?.Invoke(this, e);
}

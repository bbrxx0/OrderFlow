using Microsoft.EntityFrameworkCore;
using OrderFlow.Console.Models;

namespace OrderFlow.Console.Persistence;

public static class OrderTransactionProcessor
{
    // Transakcja: New -> Processing -> (sprawdzenie stanow magazynowych) -> zmniejszenie stanow -> Completed.
    // Jesli ktoregokolwiek produktu brakuje - rollback calej transakcji i wyjatek do wywolujacego.
    public static async Task ProcessOrderAsync(OrderFlowContext db, int orderId)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        try
        {
            var order = await db.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId)
                ?? throw new InvalidOperationException($"Zamowienie #{orderId} nie istnieje.");

            if (order.Status != OrderStatus.New)
            {
                throw new InvalidOperationException(
                    $"Zamowienie #{orderId} ma status {order.Status}, oczekiwano {OrderStatus.New}.");
            }

            order.Status = OrderStatus.Processing;
            await db.SaveChangesAsync();

            foreach (var item in order.Items)
            {
                if (item.Product.Stock < item.Quantity)
                {
                    throw new InvalidOperationException(
                        $"Brak wystarczajacego stanu magazynowego dla '{item.Product.Name}': " +
                        $"dostepne {item.Product.Stock}, wymagane {item.Quantity}.");
                }
            }

            foreach (var item in order.Items)
            {
                item.Product.Stock -= item.Quantity;
            }

            order.Status = OrderStatus.Completed;
            await db.SaveChangesAsync();

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}

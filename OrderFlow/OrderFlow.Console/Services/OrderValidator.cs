using OrderFlow.Console.Models;

namespace OrderFlow.Console.Services;

// Własny delegat - sygnatura zwraca bool i przekazuje komunikat błędu przez out,
// dzięki czemu reguła może od razu opisać co konkretnie jest nie tak z zamówieniem.
public delegate bool ValidationRule(Order order, out string errorMessage);

public static class OrderValidator
{
    private const decimal MaxOrderAmount = 10000m;

    // --- Reguły jako named methods (mechanizm 1: delegat ValidationRule) ---

    public static bool HasItems(Order order, out string errorMessage)
    {
        if (order.Items.Count == 0)
        {
            errorMessage = "Zamowienie nie ma zadnych pozycji.";
            return false;
        }

        errorMessage = string.Empty;
        return true;
    }

    public static bool AmountWithinLimit(Order order, out string errorMessage)
    {
        if (order.TotalAmount > MaxOrderAmount)
        {
            errorMessage = $"Kwota zamowienia ({order.TotalAmount} zl) przekracza limit {MaxOrderAmount} zl.";
            return false;
        }

        errorMessage = string.Empty;
        return true;
    }

    public static bool QuantitiesPositive(Order order, out string errorMessage)
    {
        if (order.Items.Any(i => i.Quantity <= 0))
        {
            errorMessage = "Co najmniej jedna pozycja ma ilosc <= 0.";
            return false;
        }

        errorMessage = string.Empty;
        return true;
    }

    private static readonly ValidationRule[] DelegateRules =
    {
        HasItems,
        AmountWithinLimit,
        QuantitiesPositive
    };

    // --- Reguły jako Func<Order, bool> + lambdy (mechanizm 2) ---

    private static readonly (Func<Order, bool> Rule, string ErrorMessage)[] FuncRules =
    {
        (order => order.OrderDate <= DateTime.Now, "Data zamowienia nie moze byc z przyszlosci."),
        (order => order.Status != OrderStatus.Cancelled, "Zamowienie anulowane nie podlega dalszej walidacji.")
    };

    // Łączy wyniki obu mechanizmów w jedną listę komunikatów błędów.
    public static List<string> ValidateAll(Order order)
    {
        var errors = new List<string>();

        foreach (var rule in DelegateRules)
        {
            if (!rule(order, out var message))
            {
                errors.Add(message);
            }
        }

        foreach (var (rule, message) in FuncRules)
        {
            if (!rule(order))
            {
                errors.Add(message);
            }
        }

        return errors;
    }
}

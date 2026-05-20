using OrderFlow.Console.Models;

namespace OrderFlow.Console.Services;

public class DiscountCalculator
{
    public decimal CalculateDiscount(Customer customer, decimal orderAmount)
    {
        var rate = 0m;

        if (customer.IsVip)
        {
            rate += 0.10m;
        }

        if (orderAmount > 1000m)
        {
            rate += 0.05m;
        }

        if (customer.IsVip && orderAmount > 5000m)
        {
            rate += 0.05m;
        }

        return orderAmount * Cap(rate);
    }

    internal static decimal Cap(decimal rate) => Math.Min(rate, 0.25m);
}

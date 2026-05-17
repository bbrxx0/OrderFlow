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

        return orderAmount * rate;
    }
}

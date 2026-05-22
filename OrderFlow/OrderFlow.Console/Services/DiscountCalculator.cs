using OrderFlow.Console.Models;

namespace OrderFlow.Console.Services;

public class DiscountCalculator
{
    internal const decimal VipDiscountRate = 0.10m;
    internal const decimal HighValueDiscountRate = 0.05m;
    internal const decimal VipHighValueBonusRate = 0.05m;
    internal const decimal HighValueThreshold = 1000m;
    internal const decimal VipHighValueThreshold = 5000m;
    internal const decimal MaxDiscountRate = 0.25m;

    public decimal CalculateDiscount(Customer customer, decimal orderAmount)
    {
        var rate = ComputeRate(customer, orderAmount);
        return orderAmount * rate;
    }

    internal static decimal ComputeRate(Customer customer, decimal orderAmount)
    {
        var rate = 0m;

        if (customer.IsVip)
        {
            rate += VipDiscountRate;
        }

        if (IsHighValue(orderAmount))
        {
            rate += HighValueDiscountRate;
        }

        if (customer.IsVip && IsVipHighValue(orderAmount))
        {
            rate += VipHighValueBonusRate;
        }

        return Cap(rate);
    }

    private static bool IsHighValue(decimal orderAmount) => orderAmount > HighValueThreshold;

    private static bool IsVipHighValue(decimal orderAmount) => orderAmount > VipHighValueThreshold;

    internal static decimal Cap(decimal rate) => Math.Min(rate, MaxDiscountRate);
}

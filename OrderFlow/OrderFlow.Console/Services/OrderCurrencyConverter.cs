using OrderFlow.Console.Models;

namespace OrderFlow.Console.Services;

public class OrderCurrencyConverter
{
    private readonly ICurrencyService _currencyService;

    public OrderCurrencyConverter(ICurrencyService currencyService)
    {
        _currencyService = currencyService;
    }

    public Task<decimal> ConvertOrderTotalAsync(Order order, string targetCurrency)
        => _currencyService.ConvertAsync(order.TotalAmount, "PLN", targetCurrency);
}

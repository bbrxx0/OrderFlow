using System.Net;
using System.Text;
using OrderFlow.Console.Services;

namespace OrderFlow.Tests;

public class CurrencyServiceTests
{
    private static HttpClient CreateClient(TestHttpMessageHandler handler)
        => new(handler) { BaseAddress = new Uri("https://api.nbp.pl/") };

    private static HttpResponseMessage JsonResponse(HttpStatusCode status, string json)
        => new(status) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

    private const string UsdRateJson =
        """{"table":"A","currency":"dolar amerykanski","code":"USD","rates":[{"no":"093/A/NBP/2026","effectiveDate":"2026-05-13","mid":4.0123}]}""";

    [Fact]
    public async Task GetRateAsync_PoprawnaWaluta_ZwracaKursZApi()
    {
        // Arrange
        var handler = new TestHttpMessageHandler(_ => JsonResponse(HttpStatusCode.OK, UsdRateJson));
        var service = new CurrencyService(CreateClient(handler));

        // Act
        var rate = await service.GetRateAsync("USD");

        // Assert
        Assert.Equal(4.0123m, rate);
    }

    [Fact]
    public async Task GetRateAsync_Pln_ZwracaJedenBezWywolaniaApi()
    {
        // Arrange
        var handler = new TestHttpMessageHandler(_ => JsonResponse(HttpStatusCode.OK, UsdRateJson));
        var service = new CurrencyService(CreateClient(handler));

        // Act
        var rate = await service.GetRateAsync("PLN");

        // Assert
        Assert.Equal(1.0m, rate);
        Assert.Equal(0, handler.CallCount);
    }

    [Fact]
    public async Task GetRateAsync_NieistniejacaWaluta404_ZwracaNull()
    {
        // Arrange
        var handler = new TestHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.NotFound));
        var service = new CurrencyService(CreateClient(handler));

        // Act
        var rate = await service.GetRateAsync("XXX");

        // Assert
        Assert.Null(rate);
    }

    [Fact]
    public async Task GetRateAsync_Blad500_RzucaCurrencyServiceException()
    {
        // Arrange
        var handler = new TestHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.InternalServerError));
        var service = new CurrencyService(CreateClient(handler));

        // Act & Assert
        await Assert.ThrowsAsync<CurrencyServiceException>(() => service.GetRateAsync("USD"));
    }

    [Fact]
    public async Task ConvertAsync_DwieRozneWalutyNiezerowe_PrzeliczaPoprawnie()
    {
        // Arrange - USD = 4.00 PLN, EUR = 4.30 PLN
        var handler = new TestHttpMessageHandler(request =>
        {
            var path = request.RequestUri!.AbsolutePath;
            var json = path.Contains("/USD/")
                ? """{"table":"A","currency":"usd","code":"USD","rates":[{"no":"1","effectiveDate":"2026-05-13","mid":4.00}]}"""
                : """{"table":"A","currency":"eur","code":"EUR","rates":[{"no":"1","effectiveDate":"2026-05-13","mid":4.30}]}""";
            return JsonResponse(HttpStatusCode.OK, json);
        });
        var service = new CurrencyService(CreateClient(handler));

        // Act
        var result = await service.ConvertAsync(100m, "USD", "EUR");

        // Assert - 100 USD = 400 PLN = 400/4.30 EUR
        Assert.Equal(400m / 4.30m, result);
    }

    [Fact]
    public async Task GetRateAsync_WywolujePoprawnyUrl()
    {
        // Arrange
        var handler = new TestHttpMessageHandler(_ => JsonResponse(HttpStatusCode.OK, UsdRateJson));
        var service = new CurrencyService(CreateClient(handler));

        // Act
        await service.GetRateAsync("USD");

        // Assert
        Assert.NotNull(handler.LastRequest);
        Assert.Equal("/api/exchangerates/rates/A/USD/", handler.LastRequest!.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task GetRateAsync_WywolaneDwaRazyDlaTejSamejWaluty_ApiPytaneTylkoRaz()
    {
        // Arrange (bonus: cache)
        var handler = new TestHttpMessageHandler(_ => JsonResponse(HttpStatusCode.OK, UsdRateJson));
        var service = new CurrencyService(CreateClient(handler));

        // Act
        await service.GetRateAsync("USD");
        await service.GetRateAsync("USD");

        // Assert
        Assert.Equal(1, handler.CallCount);
    }
}

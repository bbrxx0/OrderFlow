using System.Collections.Concurrent;
using System.Net;
using System.Text.Json;

namespace OrderFlow.Console.Services;

public class CurrencyService : ICurrencyService
{
    private readonly HttpClient _httpClient;

    // Bonus: prosty cache w pamieci - kurs pobrany raz w danej sesji nie jest pobierany ponownie.
    private readonly ConcurrentDictionary<string, decimal?> _rateCache = new();

    public CurrencyService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<decimal?> GetRateAsync(string currencyCode)
    {
        var code = currencyCode.ToUpperInvariant();

        if (code == "PLN")
        {
            return 1.0m;
        }

        if (_rateCache.TryGetValue(code, out var cachedRate))
        {
            return cachedRate;
        }

        var response = await _httpClient.GetAsync($"api/exchangerates/rates/A/{code}/?format=json");

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            _rateCache[code] = null;
            return null;
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new CurrencyServiceException(
                $"NBP API zwrocilo blad {(int)response.StatusCode} dla waluty {code}.");
        }

        var json = await response.Content.ReadAsStringAsync();
        NbpRateResponse? parsed;
        try
        {
            parsed = JsonSerializer.Deserialize<NbpRateResponse>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
        catch (JsonException ex)
        {
            throw new CurrencyServiceException($"Nie udalo sie odczytac odpowiedzi NBP dla waluty {code}.", ex);
        }

        var rate = parsed?.Rates.FirstOrDefault()?.Mid
            ?? throw new CurrencyServiceException($"Odpowiedz NBP dla waluty {code} nie zawiera kursu.");

        _rateCache[code] = rate;
        return rate;
    }

    // Konwersja przez PLN jako wspolny mianownik: kwota -> PLN -> waluta docelowa.
    public async Task<decimal> ConvertAsync(decimal amount, string fromCurrency, string toCurrency)
    {
        var fromRate = await GetRateAsync(fromCurrency)
            ?? throw new CurrencyServiceException($"Nieznana waluta zrodlowa: {fromCurrency}.");
        var toRate = await GetRateAsync(toCurrency)
            ?? throw new CurrencyServiceException($"Nieznana waluta docelowa: {toCurrency}.");

        var amountInPln = amount * fromRate;
        return amountInPln / toRate;
    }
}

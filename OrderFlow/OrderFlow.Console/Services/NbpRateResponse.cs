namespace OrderFlow.Console.Services;

// Ksztalt JSON-a zwracanego przez https://api.nbp.pl/api/exchangerates/rates/A/{kod}/?format=json
internal class NbpRateResponse
{
    public string Table { get; set; } = string.Empty;
    public string Currency { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public List<NbpRate> Rates { get; set; } = new();
}

internal class NbpRate
{
    public string No { get; set; } = string.Empty;
    public DateOnly EffectiveDate { get; set; }
    public decimal Mid { get; set; }
}

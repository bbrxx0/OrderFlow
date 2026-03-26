using OrderFlow.Console.Data;
using OrderFlow.Console.Models;
using OrderFlow.Console.Services;

// ============================================================
// Zadanie 1 - Model domenowy i dane testowe
// ============================================================
Console.WriteLine("========== ZADANIE 1: Dane testowe ==========");

Console.WriteLine("\nProdukty:");
foreach (var p in SampleData.Products)
{
    Console.WriteLine($"  {p.Name} | {p.Category} | {p.Price} zl");
}

Console.WriteLine("\nKlienci:");
foreach (var c in SampleData.Customers)
{
    Console.WriteLine($"  {c.Name} | {c.City} | VIP: {c.IsVip}");
}

Console.WriteLine("\nZamowienia:");
foreach (var o in SampleData.Orders)
{
    Console.WriteLine($"\n  Zamowienie #{o.Id} | Klient: {o.Customer.Name} | Status: {o.Status} | Data: {o.OrderDate:yyyy-MM-dd}");
    foreach (var item in o.Items)
    {
        Console.WriteLine($"    - {item.Product.Name} x{item.Quantity} = {item.TotalPrice} zl");
    }
    Console.WriteLine($"    SUMA: {o.TotalAmount} zl");
}

// ============================================================
// Zadanie 2 - Delegaty i walidacja zamówień
// ============================================================
Console.WriteLine("\n\n========== ZADANIE 2: Walidacja ==========");

var goodOrder = SampleData.Orders[1]; // kompletne zamowienie bez naruszen
var badOrder = SampleData.Orders[5];  // data z przyszlosci + ujemna ilosc

Console.WriteLine($"\nWalidacja zamowienia #{goodOrder.Id} (powinno przejsc):");
PrintValidationResult(OrderValidator.ValidateAll(goodOrder));

Console.WriteLine($"\nWalidacja zamowienia #{badOrder.Id} (powinno zlamac kilka regul):");
PrintValidationResult(OrderValidator.ValidateAll(badOrder));

void PrintValidationResult(List<string> errors)
{
    if (errors.Count == 0)
    {
        Console.WriteLine("  OK - brak bledow.");
    }
    else
    {
        foreach (var err in errors)
        {
            Console.WriteLine($"  BLAD: {err}");
        }
    }
}

// ============================================================
// Zadanie 3 - Action, Func, Predicate
// ============================================================
Console.WriteLine("\n\n========== ZADANIE 3: Predicate / Action / Func ==========");

var processor = new OrderProcessor(SampleData.Orders);

Console.WriteLine("\nZamowienia VIP (Predicate<Order>):");
processor.Filter(OrderProcessor.BelongsToVip).ForEach(o => OrderProcessor.PrintSummary(o));

Console.WriteLine("\nZamowienia o wysokiej wartosci > 1000 zl (Predicate<Order>):");
processor.Filter(OrderProcessor.IsHighValue).ForEach(o => OrderProcessor.PrintSummary(o));

Console.WriteLine("\nWypisanie wszystkich zamowien (Action<Order>):");
processor.ForEach(OrderProcessor.PrintSummary);

Console.WriteLine("\nOznaczanie nowych zamowien jako Processing (Action<Order>):");
processor.ForEach(OrderProcessor.MarkAsProcessing);
processor.ForEach(OrderProcessor.PrintSummary);

Console.WriteLine("\nProjekcja na typ anonimowy (Func<Order, T>):");
var projected = processor.Project(o => new { o.Id, Klient = o.Customer.Name, o.TotalAmount });
foreach (var item in projected)
{
    Console.WriteLine($"  #{item.Id} | {item.Klient} | {item.TotalAmount} zl");
}

Console.WriteLine("\nAgregacje (Func<IEnumerable<Order>, decimal>):");
Console.WriteLine($"  Suma:    {processor.Aggregate(OrderProcessor.SumTotal)} zl");
Console.WriteLine($"  Srednia: {processor.Aggregate(OrderProcessor.AverageTotal):F2} zl");
Console.WriteLine($"  Max:     {processor.Aggregate(OrderProcessor.MaxTotal)} zl");

Console.WriteLine("\nLancuch: filtruj (Predicate) -> sortuj (Func) -> top 2 -> wypisz (Action):");
processor.ShowTopN(
    o => o.Status != OrderStatus.Cancelled,
    o => o.TotalAmount,
    2,
    OrderProcessor.PrintSummary);

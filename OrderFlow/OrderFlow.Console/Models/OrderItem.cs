using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace OrderFlow.Console.Models;

public class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    [JsonIgnore]
    [XmlIgnore]
    public Order Order { get; set; } = default!;

    public int ProductId { get; set; }
    public Product Product { get; set; } = default!;

    [XmlAttribute]
    public int Quantity { get; set; }

    // Cena "zamrozona" w momencie zlozenia zamowienia - niezalezna od pozniejszych zmian Product.Price.
    public decimal UnitPrice { get; set; }

    [JsonIgnore]
    [XmlIgnore]
    public decimal TotalPrice => UnitPrice * Quantity;
}

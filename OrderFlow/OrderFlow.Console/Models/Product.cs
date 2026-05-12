using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace OrderFlow.Console.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }

    // Nawigacja EF (1:N od strony Product) - ignorowana w JSON/XML, zeby nie tworzyc cyklu
    // Product -> OrderItems -> OrderItem -> Product przy serializacji.
    [JsonIgnore]
    [XmlIgnore]
    public List<OrderItem> OrderItems { get; set; } = new();
}

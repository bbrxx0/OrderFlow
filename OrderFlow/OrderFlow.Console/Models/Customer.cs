using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace OrderFlow.Console.Models;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;

    [JsonPropertyName("vip")]
    public bool IsVip { get; set; }

    public string? Email { get; set; }

    // Nawigacja EF (1:N od strony Customer) - ignorowana w JSON/XML (cykl Customer -> Orders -> Order -> Customer).
    [JsonIgnore]
    [XmlIgnore]
    public List<Order> Orders { get; set; } = new();
}

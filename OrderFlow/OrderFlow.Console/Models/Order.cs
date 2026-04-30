using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace OrderFlow.Console.Models;

public class Order
{
    [JsonPropertyName("orderId")]
    [XmlAttribute("id")]
    public int Id { get; set; }

    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = default!;
    public List<OrderItem> Items { get; set; } = new();

    [XmlElement("Data")]
    public DateTime OrderDate { get; set; }

    public OrderStatus Status { get; set; }
    public string? Notes { get; set; }

    // Wartosc wyliczana z Items - nie ma sensu jej zapisywac, wraca po odczycie automatycznie.
    [JsonIgnore]
    [XmlIgnore]
    public decimal TotalAmount => Items.Sum(i => i.TotalPrice);
}

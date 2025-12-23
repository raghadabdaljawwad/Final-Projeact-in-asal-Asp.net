using System.Text.Json.Serialization;

namespace ECOMMERCESYSTEMAPI.Models;

public class Order
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public decimal TotalAmount { get; set; }

    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    [JsonIgnore]

    public List<OrderItem> OrderItems { get; set; } = new();
    public ShippingStatus ?ShippingStatus { get; set; } 
}

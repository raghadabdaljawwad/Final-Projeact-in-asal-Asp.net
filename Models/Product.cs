using System.Text.Json.Serialization;

namespace ECOMMERCESYSTEMAPI.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public string Color { get; set; } = "";
    public int Stock { get; set; }

    public int ProductCategoryId { get; set; }
    public ProductCategory? ProductCategory { get; set; }
    [JsonIgnore]

    public List<OrderItem> OrderItems { get; set; } = new();
    public List<CartItem> CartItems { get; set; } = new();
}

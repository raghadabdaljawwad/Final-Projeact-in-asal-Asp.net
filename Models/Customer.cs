using System.Text.Json.Serialization;

namespace ECOMMERCESYSTEMAPI.Models;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public List<Address> Addresses { get; set; } = new();
    [JsonIgnore]

    public List<Order> Orders { get; set; } = new();
}

using System.Text.Json.Serialization;

namespace ECOMMERCESYSTEMAPI.Models;

public class ShippingStatus
{
    public int Id { get; set; }
    public string Status { get; set; } = ""; 

    public int OrderId { get; set; }
    [JsonIgnore]

    public Order? Order { get; set; }   
}

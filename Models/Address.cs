using System.Text.Json.Serialization; 

namespace ECOMMERCESYSTEMAPI.Models;

public class Address
{
    public int Id { get; set; }
    public string Street { get; set; } = "";
    public string City { get; set; } = "";
    public string State { get; set; } = "";
    public string PostalCode { get; set; } = "";

    public int CustomerId { get; set; }

    [JsonIgnore] // ãäÚ ÊÍæíá Customer Åáì JSON áÊÌäÈ ÇáÏæÑÉ
    public Customer? Customer { get; set; }
}

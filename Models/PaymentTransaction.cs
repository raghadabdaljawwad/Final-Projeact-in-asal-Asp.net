namespace ECOMMERCESYSTEMAPI.Models;

public class PaymentTransaction
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; } = DateTime.Now;
    public string PaymentMethod { get; set; } = "";
    public bool IsSuccessful { get; set; }

    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
}

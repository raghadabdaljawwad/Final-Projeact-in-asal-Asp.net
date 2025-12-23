using ECOMMERCESYSTEMAPI.Models;

namespace ECOMMERCESYSTEMAPI.Services.Interfaces;

public interface IPaymentService
{
    Task<List<PaymentTransaction>> GetAllPaymentsAsync();
    Task<PaymentTransaction?> GetPaymentByIdAsync(int id);
    Task AddPaymentAsync(PaymentTransaction payment);
    Task UpdatePaymentAsync(PaymentTransaction payment);
    Task DeletePaymentAsync(int id);
}

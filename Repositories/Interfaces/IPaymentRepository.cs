using ECOMMERCESYSTEMAPI.Models;

namespace ECOMMERCESYSTEMAPI.Repositories.Interfaces;

public interface IPaymentRepository
{
    Task<List<PaymentTransaction>> GetAllAsync();
    Task<PaymentTransaction?> GetByIdAsync(int id);
    Task AddAsync(PaymentTransaction payment);
    Task UpdateAsync(PaymentTransaction payment);
    Task DeleteAsync(int id);
}

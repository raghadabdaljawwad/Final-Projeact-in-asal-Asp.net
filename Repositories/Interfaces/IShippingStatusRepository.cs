using ECOMMERCESYSTEMAPI.Models;

namespace ECOMMERCESYSTEMAPI.Repositories.Interfaces;

public interface IShippingStatusRepository
{
    Task<List<ShippingStatus>> GetAllAsync();
    Task<ShippingStatus?> GetByIdAsync(int id);
    Task AddAsync(ShippingStatus status);
    Task UpdateAsync(ShippingStatus status);
    Task DeleteAsync(int id);

    
    Task<bool> OrderExistsAsync(int orderId);
}

using ECOMMERCESYSTEMAPI.Models;

namespace ECOMMERCESYSTEMAPI.Services.Interfaces;

public interface IShippingStatusService
{
    Task<List<ShippingStatus>> GetAllShippingStatusesAsync();
    Task<ShippingStatus?> GetShippingStatusByIdAsync(int id);
    Task AddShippingStatusAsync(ShippingStatus status);
    Task UpdateShippingStatusAsync(ShippingStatus status);
    Task DeleteShippingStatusAsync(int id);

   
    Task<bool> CanAddShippingStatusAsync(ShippingStatus status);
}

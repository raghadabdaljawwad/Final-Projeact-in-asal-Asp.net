using ECOMMERCESYSTEMAPI.Models;
using ECOMMERCESYSTEMAPI.Repositories.Interfaces;
using ECOMMERCESYSTEMAPI.Services.Interfaces;

namespace ECOMMERCESYSTEMAPI.Services;

public class ShippingStatusService : IShippingStatusService
{
    private readonly IShippingStatusRepository _shippingStatusRepository;

    public ShippingStatusService(IShippingStatusRepository shippingStatusRepository) =>
        _shippingStatusRepository = shippingStatusRepository;

    public async Task<List<ShippingStatus>> GetAllShippingStatusesAsync() =>
        await _shippingStatusRepository.GetAllAsync();

    public async Task<ShippingStatus?> GetShippingStatusByIdAsync(int id) =>
        await _shippingStatusRepository.GetByIdAsync(id);

    public async Task AddShippingStatusAsync(ShippingStatus status) =>
        await _shippingStatusRepository.AddAsync(status);

    public async Task UpdateShippingStatusAsync(ShippingStatus status) =>
        await _shippingStatusRepository.UpdateAsync(status);

    public async Task DeleteShippingStatusAsync(int id) =>
        await _shippingStatusRepository.DeleteAsync(id);

    public async Task<bool> CanAddShippingStatusAsync(ShippingStatus status)
    {
      
        var orderExists = await _shippingStatusRepository.OrderExistsAsync(status.OrderId);

        if (!orderExists) return false;

        
        var allStatuses = await _shippingStatusRepository.GetAllAsync();
        var statusExists = allStatuses.Any(s => s.OrderId == status.OrderId && s.Status == status.Status);

        return !statusExists;
    }
}

using ECOMMERCESYSTEMAPI.Data;
using ECOMMERCESYSTEMAPI.Models;
using ECOMMERCESYSTEMAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECOMMERCESYSTEMAPI.Repositories;

public class ShippingStatusRepository : IShippingStatusRepository
{
    private readonly AppDbContext _context;

    public ShippingStatusRepository(AppDbContext context) => _context = context;

    public async Task<List<ShippingStatus>> GetAllAsync() =>
        await _context.ShippingStatuses.Include(s => s.Order).ToListAsync();

    public async Task<ShippingStatus?> GetByIdAsync(int id) =>
        await _context.ShippingStatuses.Include(s => s.Order).FirstOrDefaultAsync(s => s.Id == id);

    public async Task AddAsync(ShippingStatus status)
    {
        _context.ShippingStatuses.Add(status);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(ShippingStatus status)
    {
        _context.ShippingStatuses.Update(status);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var status = await _context.ShippingStatuses.FindAsync(id);
        if (status != null)
        {
            _context.ShippingStatuses.Remove(status);
            await _context.SaveChangesAsync();
        }
    }

    
    public async Task<bool> OrderExistsAsync(int orderId) =>
        await _context.Orders.AnyAsync(o => o.Id == orderId);
}

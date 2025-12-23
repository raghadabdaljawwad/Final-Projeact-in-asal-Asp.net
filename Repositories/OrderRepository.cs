using ECOMMERCESYSTEMAPI.Data;
using ECOMMERCESYSTEMAPI.Models;
using ECOMMERCESYSTEMAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECOMMERCESYSTEMAPI.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;

    public OrderRepository(AppDbContext context) => _context = context;

    public async Task<List<Order>> GetAllAsync() =>
        await _context.Orders.Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
                             .Include(o => o.Customer)
                             .Include(o => o.ShippingStatus)
                             .ToListAsync();

    public async Task<Order?> GetByIdAsync(int id) =>
        await _context.Orders.Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
                             .Include(o => o.Customer)
                             .Include(o => o.ShippingStatus)
                             .FirstOrDefaultAsync(o => o.Id == id);

    public async Task AddAsync(Order order)
    {
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Order order)
    {
        _context.Orders.Update(order);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order != null)
        {
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
        }
    }
}

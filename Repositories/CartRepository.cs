using ECOMMERCESYSTEMAPI.Data;
using ECOMMERCESYSTEMAPI.Models;
using ECOMMERCESYSTEMAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECOMMERCESYSTEMAPI.Repositories;

public class CartRepository : ICartRepository
{
    private readonly AppDbContext _context;

    public CartRepository(AppDbContext context) => _context = context;

    public async Task<List<CartItem>> GetAllByCustomerAsync(int customerId) =>
        await _context.CartItems.Include(c => c.Product)
                                .Where(c => c.CustomerId == customerId)
                                .ToListAsync();

    public async Task<CartItem?> GetByIdAsync(int id) =>
        await _context.CartItems.Include(c => c.Product)
                                .FirstOrDefaultAsync(c => c.Id == id);

    public async Task AddAsync(CartItem cartItem)
    {
        _context.CartItems.Add(cartItem);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(CartItem cartItem)
    {
        _context.CartItems.Update(cartItem);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var item = await _context.CartItems.FindAsync(id);
        if (item != null)
        {
            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();
        }
    }
}

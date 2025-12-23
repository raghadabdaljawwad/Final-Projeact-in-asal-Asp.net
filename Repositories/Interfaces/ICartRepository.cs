using ECOMMERCESYSTEMAPI.Models;

namespace ECOMMERCESYSTEMAPI.Repositories.Interfaces;

public interface ICartRepository
{
    Task<List<CartItem>> GetAllByCustomerAsync(int customerId);
    Task<CartItem?> GetByIdAsync(int id);
    Task AddAsync(CartItem cartItem);
    Task UpdateAsync(CartItem cartItem);
    Task DeleteAsync(int id);
}

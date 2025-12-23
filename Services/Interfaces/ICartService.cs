using ECOMMERCESYSTEMAPI.Models;

namespace ECOMMERCESYSTEMAPI.Services.Interfaces;

public interface ICartService
{
    Task<List<CartItem>> GetCartItemsByCustomerAsync(int customerId);
    Task<CartItem?> GetCartItemByIdAsync(int id);
    Task AddCartItemAsync(CartItem cartItem);
    Task UpdateCartItemAsync(CartItem cartItem);
    Task DeleteCartItemAsync(int id);
}

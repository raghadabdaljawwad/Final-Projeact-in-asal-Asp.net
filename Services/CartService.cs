using ECOMMERCESYSTEMAPI.Models;
using ECOMMERCESYSTEMAPI.Repositories.Interfaces;
using ECOMMERCESYSTEMAPI.Services.Interfaces;

namespace ECOMMERCESYSTEMAPI.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;

    public CartService(ICartRepository cartRepository) => _cartRepository = cartRepository;

    public async Task<List<CartItem>> GetCartItemsByCustomerAsync(int customerId) =>
        await _cartRepository.GetAllByCustomerAsync(customerId);

    public async Task<CartItem?> GetCartItemByIdAsync(int id) => await _cartRepository.GetByIdAsync(id);
    public async Task AddCartItemAsync(CartItem cartItem) => await _cartRepository.AddAsync(cartItem);
    public async Task UpdateCartItemAsync(CartItem cartItem) => await _cartRepository.UpdateAsync(cartItem);
    public async Task DeleteCartItemAsync(int id) => await _cartRepository.DeleteAsync(id);
}

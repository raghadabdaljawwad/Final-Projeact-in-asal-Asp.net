using ECOMMERCESYSTEMAPI.Models;
using ECOMMERCESYSTEMAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ECOMMERCESYSTEMAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService) => _cartService = cartService;

    // GET: api/Cart/33
    [HttpGet("{customerId}")]
    public async Task<IActionResult> GetCartItems(int customerId)
    {
        var items = await _cartService.GetCartItemsByCustomerAsync(customerId);
        return Ok(items);
    }

    
    [HttpPost]
    public async Task<IActionResult> AddCartItem(CartItemDto cartItemDto)
    {
       
        var cartItem = new CartItem
        {
            Quantity = cartItemDto.Quantity,
            CustomerId = cartItemDto.CustomerId,
            ProductId = cartItemDto.ProductId
        };

        await _cartService.AddCartItemAsync(cartItem);
        return CreatedAtAction(nameof(GetCartItems), new { customerId = cartItem.CustomerId }, cartItem);
    }

    
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCartItem(int id, CartItemDto cartItemDto)
    {
        var cartItem = new CartItem
        {
            Id = id,
            Quantity = cartItemDto.Quantity,
            CustomerId = cartItemDto.CustomerId,
            ProductId = cartItemDto.ProductId
        };

        await _cartService.UpdateCartItemAsync(cartItem);
        return NoContent();
    }

    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCartItem(int id)
    {
        await _cartService.DeleteCartItemAsync(id);
        return NoContent();
    }
}


public class CartItemDto
{
    public int Quantity { get; set; }
    public int CustomerId { get; set; }
    public int ProductId { get; set; }
}

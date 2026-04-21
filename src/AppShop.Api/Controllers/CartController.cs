using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AppShop.Api.Data;
using AppShop.Api.Models;

namespace AppShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly AppDbContext _context;

    public CartController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Cart?merchantId=1
    [HttpGet]
    public async Task<ActionResult<List<CartItemDto>>> GetCartItems(int merchantId)
    {
        var items = await _context.CartItems
            .Include(c => c.Product)
            .Where(c => c.MerchantId == merchantId)
            .ToListAsync();

        return items.Select(i => new CartItemDto
        {
            Id = i.Id,
            MerchantId = i.MerchantId,
            ProductId = i.ProductId,
            Quantity = i.Quantity,
            ProductName = i.Product?.Name,
            ProductPrice = i.Product?.Price ?? 0,
            ProductImageUrl = GetFirstImageUrl(i.Product?.ImageUrl),
            Stock = i.Product?.Stock ?? 0
        }).ToList();
    }

    private static string? GetFirstImageUrl(string? imageUrlsStr)
    {
        if (string.IsNullOrEmpty(imageUrlsStr))
            return null;
        if (imageUrlsStr.Contains(','))
            return imageUrlsStr.Split(',').FirstOrDefault();
        return imageUrlsStr;
    }

    // POST: api/Cart
    [HttpPost]
    public async Task<ActionResult<CartItem>> AddToCart([FromBody] CartItem cartItem)
    {
        // 检查是否已存在相同商品
        var existing = await _context.CartItems
            .FirstOrDefaultAsync(c => c.MerchantId == cartItem.MerchantId && c.ProductId == cartItem.ProductId);

        if (existing != null)
        {
            existing.Quantity += cartItem.Quantity;
            await _context.SaveChangesAsync();
            return existing;
        }

        _context.CartItems.Add(cartItem);
        await _context.SaveChangesAsync();

        // 加载 Product 信息
        await _context.Entry(cartItem).Reference(c => c.Product).LoadAsync();

        return CreatedAtAction(nameof(GetCartItems), new { merchantId = cartItem.MerchantId }, cartItem);
    }

    // PUT: api/Cart/1
    [HttpPut("{id}")]
    public async Task<ActionResult<CartItem>> UpdateCartItem(int id, [FromBody] int quantity)
    {
        var cartItem = await _context.CartItems.FindAsync(id);
        if (cartItem == null)
        {
            return NotFound();
        }

        if (quantity <= 0)
        {
            _context.CartItems.Remove(cartItem);
        }
        else
        {
            cartItem.Quantity = quantity;
        }

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/Cart/1
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteCartItem(int id)
    {
        var cartItem = await _context.CartItems.FindAsync(id);
        if (cartItem == null)
        {
            return NotFound();
        }

        _context.CartItems.Remove(cartItem);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/Cart?merchantId=1
    [HttpDelete]
    public async Task<ActionResult> ClearCart(int merchantId)
    {
        var items = await _context.CartItems.Where(c => c.MerchantId == merchantId).ToListAsync();
        _context.CartItems.RemoveRange(items);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}

public class CartItemDto
{
    public int Id { get; set; }
    public int MerchantId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public string? ProductName { get; set; }
    public decimal ProductPrice { get; set; }
    public string? ProductImageUrl { get; set; }
    public int Stock { get; set; }
}

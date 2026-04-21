using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AppShop.Api.Data;
using AppShop.Api.Models;
using System.Text.Json;

namespace AppShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Products?merchantId=1
    [HttpGet]
    public async Task<ActionResult<List<ProductDto>>> GetProducts(int merchantId, int? categoryId = null, string? keyword = null)
    {
        var query = _context.Products
            .Where(p => p.MerchantId == merchantId && p.IsOnline && p.Stock > 0);

        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrEmpty(keyword))
        {
            query = query.Where(p => p.Name.Contains(keyword) || (p.Description != null && p.Description.Contains(keyword)));
        }

        var products = await query.OrderByDescending(p => p.Id).ToListAsync();

        return products.Select(p => ToDto(p)).ToList();
    }

    // GET: api/Products/1
    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            return NotFound();
        }
        return ToDto(product);
    }

    // POST: api/Products
    [HttpPost]
    public async Task<ActionResult<Product>> CreateProduct(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
    }

    // PUT: api/Products/1
    [HttpPut("{id}")]
    public async Task<ActionResult<Product>> UpdateProduct(int id, Product product)
    {
        if (id != product.Id)
        {
            return BadRequest();
        }

        var existing = await _context.Products.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.Name = product.Name;
        existing.Description = product.Description;
        existing.CategoryId = product.CategoryId;
        existing.ImageUrl = product.ImageUrl;
        existing.Price = product.Price;
        existing.OriginalPrice = product.OriginalPrice;
        existing.Stock = product.Stock;
        existing.Tags = product.Tags;
        existing.IsOnline = product.IsOnline;
        existing.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();
        return existing;
    }

    // DELETE: api/Products/1
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // PUT: api/Products/1/stock
    [HttpPut("{id}/stock")]
    public async Task<ActionResult> UpdateStock(int id, [FromBody] int quantity)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        product.Stock -= quantity;
        product.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // Helper to convert Product to DTO with imageUrl (first image) for backward compatibility
    private static ProductDto ToDto(Product p)
    {
        var imageUrls = ParseImageUrls(p.ImageUrl);
        return new ProductDto
        {
            Id = p.Id,
            MerchantId = p.MerchantId,
            CategoryId = p.CategoryId,
            Name = p.Name,
            Description = p.Description,
            ImageUrl = imageUrls.FirstOrDefault(), // First image for backward compatibility
            ImageUrls = p.ImageUrl, // All images as comma-separated string
            Price = p.Price,
            OriginalPrice = p.OriginalPrice,
            Stock = p.Stock,
            Tags = p.Tags,
            IsOnline = p.IsOnline,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt
        };
    }

    private static List<string> ParseImageUrls(string? imageUrlsStr)
    {
        if (string.IsNullOrEmpty(imageUrlsStr))
            return new List<string>();

        // Try JSON array first
        try
        {
            var urls = JsonSerializer.Deserialize<List<string>>(imageUrlsStr);
            if (urls != null && urls.Count > 0)
                return urls;
        }
        catch { }

        // Fallback to comma-separated
        if (imageUrlsStr.Contains(','))
            return imageUrlsStr.Split(',').ToList();

        // Single URL
        return new List<string> { imageUrlsStr };
    }
}

public class ProductDto
{
    public int Id { get; set; }
    public int MerchantId { get; set; }
    public int? CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; } // First image for backward compatibility
    public string? ImageUrls { get; set; } // JSON array of all images
    public decimal Price { get; set; }
    public decimal? OriginalPrice { get; set; }
    public int Stock { get; set; }
    public string? Tags { get; set; }
    public bool IsOnline { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

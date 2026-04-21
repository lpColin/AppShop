using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AppShop.Api.Data;
using AppShop.Api.Models;

namespace AppShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _context;

    public CategoriesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Categories?merchantId=1&includeDisabled=true
    [HttpGet]
    public async Task<ActionResult<List<Category>>> GetCategories(int merchantId, bool includeDisabled = false)
    {
        var query = _context.Categories.Where(c => c.MerchantId == merchantId);
        if (!includeDisabled)
        {
            query = query.Where(c => c.IsEnabled);
        }
        return await query.OrderBy(c => c.SortOrder).ToListAsync();
    }

    // POST: api/Categories
    [HttpPost]
    public async Task<ActionResult<Category>> CreateCategory([FromBody] CreateCategoryRequest request)
    {
        var category = new Category
        {
            MerchantId = request.MerchantId,
            Name = request.Name,
            SortOrder = request.SortOrder,
            IsEnabled = request.IsEnabled
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetCategories), new { merchantId = category.MerchantId }, category);
    }

    // PUT: api/Categories/1
    [HttpPut("{id}")]
    public async Task<ActionResult<Category>> UpdateCategory(int id, [FromBody] UpdateCategoryRequest request)
    {
        var existing = await _context.Categories.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.Name = request.Name;
        existing.SortOrder = request.SortOrder;
        existing.IsEnabled = request.IsEnabled;

        await _context.SaveChangesAsync();
        return existing;
    }

    // DELETE: api/Categories/1
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteCategory(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null)
        {
            return NotFound();
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}

public class CreateCategoryRequest
{
    public int MerchantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsEnabled { get; set; } = true;
}

public class UpdateCategoryRequest
{
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsEnabled { get; set; }
}
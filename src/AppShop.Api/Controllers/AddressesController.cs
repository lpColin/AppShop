using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AppShop.Api.Data;
using AppShop.Api.Models;

namespace AppShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AddressesController : ControllerBase
{
    private readonly AppDbContext _context;

    public AddressesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Addresses
    [HttpGet]
    public async Task<ActionResult<List<Address>>> GetAddresses()
    {
        return await _context.Addresses.OrderByDescending(a => a.IsDefault).ThenByDescending(a => a.Id).ToListAsync();
    }

    // GET: api/Addresses/default
    [HttpGet("default")]
    public async Task<ActionResult<Address>> GetDefaultAddress()
    {
        var address = await _context.Addresses.FirstOrDefaultAsync(a => a.IsDefault);
        if (address == null)
        {
            address = await _context.Addresses.FirstOrDefaultAsync();
        }
        if (address == null)
        {
            return NotFound(new { message = "暂无收货地址" });
        }
        return address;
    }

    // POST: api/Addresses
    [HttpPost]
    public async Task<ActionResult<Address>> CreateAddress(Address address)
    {
        // 如果设置为默认，先取消其他默认
        if (address.IsDefault)
        {
            var others = await _context.Addresses.Where(a => a.IsDefault).ToListAsync();
            foreach (var a in others)
            {
                a.IsDefault = false;
            }
        }

        _context.Addresses.Add(address);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAddresses), address);
    }

    // PUT: api/Addresses/1
    [HttpPut("{id}")]
    public async Task<ActionResult<Address>> UpdateAddress(int id, Address address)
    {
        // 如果设置为默认，先取消其他默认
        if (address.IsDefault)
        {
            var others = await _context.Addresses.Where(a => a.Id != id && a.IsDefault).ToListAsync();
            foreach (var a in others)
            {
                a.IsDefault = false;
            }
        }

        var existing = await _context.Addresses.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.ContactName = address.ContactName;
        existing.ContactPhone = address.ContactPhone;
        existing.AddressText = address.AddressText;
        existing.DoorNumber = address.DoorNumber;
        existing.IsDefault = address.IsDefault;

        await _context.SaveChangesAsync();
        return existing;
    }

    // DELETE: api/Addresses/1
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteAddress(int id)
    {
        var address = await _context.Addresses.FindAsync(id);
        if (address == null)
        {
            return NotFound();
        }

        _context.Addresses.Remove(address);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}

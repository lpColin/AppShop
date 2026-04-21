using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AppShop.Api.Data;
using AppShop.Api.Models;

namespace AppShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MerchantsController : ControllerBase
{
    private readonly AppDbContext _context;

    public MerchantsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Merchants/1
    [HttpGet("{id}")]
    public async Task<ActionResult<Merchant>> GetMerchant(int id)
    {
        var merchant = await _context.Merchants.FindAsync(id);
        if (merchant == null)
        {
            return NotFound(new { message = "商家不存在" });
        }
        return merchant;
    }

    // GET: api/Merchants/1/delivery-config
    [HttpGet("{id}/delivery-config")]
    public async Task<ActionResult<object>> GetDeliveryConfig(int id)
    {
        var merchant = await _context.Merchants.FindAsync(id);
        if (merchant == null)
        {
            return NotFound(new { message = "商家不存在" });
        }

        return new
        {
            enableSelfPickup = merchant.EnableSelfPickup,
            enableDelivery = merchant.EnableDelivery,
            deliveryFee = merchant.DeliveryFee,
            freeDeliveryThreshold = merchant.FreeDeliveryThreshold,
            deliveryNote = merchant.DeliveryNote,
            selfPickupNote = merchant.SelfPickupNote,
            address = merchant.Address,
            businessHours = merchant.BusinessHours
        };
    }

    // PUT: api/Merchants/1
    [HttpPut("{id}")]
    public async Task<ActionResult<Merchant>> UpdateMerchant(int id, [FromBody] UpdateMerchantRequest request)
    {
        var existing = await _context.Merchants.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.Name = request.Name;
        existing.Description = request.Description;
        existing.Avatar = request.Avatar;
        existing.BackgroundImage = request.BackgroundImage;
        existing.Phone = request.Phone;
        existing.Address = request.Address;
        existing.BusinessHours = request.BusinessHours;
        existing.Notice = request.Notice;
        existing.IsOpen = request.IsOpen;
        existing.EnableSelfPickup = request.EnableSelfPickup;
        existing.EnableDelivery = request.EnableDelivery;
        existing.DeliveryFee = request.DeliveryFee;
        existing.FreeDeliveryThreshold = request.FreeDeliveryThreshold;
        existing.DeliveryNote = request.DeliveryNote;
        existing.SelfPickupNote = request.SelfPickupNote;
        existing.PaymentQrCode = request.PaymentQrCode;
        existing.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();
        return existing;
    }
}

public class UpdateMerchantRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Avatar { get; set; }
    public string? BackgroundImage { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? BusinessHours { get; set; }
    public string? Notice { get; set; }
    public bool IsOpen { get; set; }
    public bool EnableSelfPickup { get; set; }
    public bool EnableDelivery { get; set; }
    public decimal DeliveryFee { get; set; }
    public decimal FreeDeliveryThreshold { get; set; }
    public string? DeliveryNote { get; set; }
    public string? SelfPickupNote { get; set; }
    public string? PaymentQrCode { get; set; }
}

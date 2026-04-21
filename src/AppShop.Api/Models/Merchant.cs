using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace AppShop.Api.Models;

public class Merchant
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    [MaxLength(255)]
    public string? Avatar { get; set; }

    [MaxLength(255)]
    public string? BackgroundImage { get; set; }

    [MaxLength(200)]
    public string? Phone { get; set; }

    [MaxLength(500)]
    public string? Address { get; set; }

    [MaxLength(100)]
    public string? BusinessHours { get; set; }

    [MaxLength(1000)]
    public string? Notice { get; set; }

    public bool IsOpen { get; set; } = true;

    public bool EnableSelfPickup { get; set; } = true;

    public bool EnableDelivery { get; set; } = true;

    [Column(TypeName = "decimal(10,2)")]
    public decimal DeliveryFee { get; set; } = 0;

    [Column(TypeName = "decimal(10,2)")]
    public decimal FreeDeliveryThreshold { get; set; } = 29;

    [MaxLength(500)]
    public string? DeliveryNote { get; set; }

    [MaxLength(500)]
    public string? SelfPickupNote { get; set; }

    [MaxLength(500)]
    public string? PaymentQrCode { get; set; }  // 收款二维码

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    // Navigation properties - add JsonIgnore to prevent circular reference
    [JsonIgnore]
    public ICollection<Category> Categories { get; set; } = new List<Category>();
    [JsonIgnore]
    public ICollection<Product> Products { get; set; } = new List<Product>();
    [JsonIgnore]
    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    [JsonIgnore]
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}

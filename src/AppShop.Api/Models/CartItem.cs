using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppShop.Api.Models;

public class CartItem
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int MerchantId { get; set; }

    [Required]
    public int ProductId { get; set; }

    [Required]
    public int Quantity { get; set; } = 1;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation properties
    [ForeignKey("MerchantId")]
    public Merchant? Merchant { get; set; }

    [ForeignKey("ProductId")]
    public Product? Product { get; set; }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace AppShop.Api.Models;

public class Category
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int MerchantId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public int SortOrder { get; set; } = 0;

    public bool IsEnabled { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation properties - add JsonIgnore to prevent circular reference
    [JsonIgnore]
    [ForeignKey("MerchantId")]
    public Merchant? Merchant { get; set; }

    [JsonIgnore]
    public ICollection<Product> Products { get; set; } = new List<Product>();
}

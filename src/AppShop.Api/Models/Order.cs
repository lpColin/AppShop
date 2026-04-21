using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppShop.Api.Models;

public enum OrderStatus
{
    Pending = 0,      // 待支付
    Paid = 1,         // 已支付待接单
    Accepted = 2,     // 已接单
    Delivering = 3,   // 配送中
    Completed = 4,    // 已完成
    Cancelled = 5     // 已取消
}

public enum DeliveryType
{
    SelfPickup = 0,  // 自提
    Delivery = 1      // 送货上门
}

public class Order
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string OrderNo { get; set; } = string.Empty;

    [Required]
    public int MerchantId { get; set; }

    [Required]
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    [Required]
    public DeliveryType DeliveryType { get; set; } = DeliveryType.Delivery;

    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalAmount { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal DeliveryFee { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal ActualAmount { get; set; }

    // 自提信息
    [MaxLength(100)]
    public string? PickupName { get; set; }

    [MaxLength(20)]
    public string? PickupPhone { get; set; }

    // 送货上门信息 (关联 Address)
    public int? AddressId { get; set; }

    [MaxLength(500)]
    public string? DeliveryAddress { get; set; }

    [MaxLength(100)]
    public string? DeliveryDoorNumber { get; set; }

    [MaxLength(20)]
    public string? DeliveryContactName { get; set; }

    [MaxLength(20)]
    public string? DeliveryContactPhone { get; set; }

    [MaxLength(500)]
    public string? Remark { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime? PaidAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    [MaxLength(500)]
    public string? PaymentScreenshot { get; set; }  // 顾客上传的支付凭证截图

    // Navigation properties
    [ForeignKey("MerchantId")]
    public Merchant? Merchant { get; set; }

    [ForeignKey("AddressId")]
    public Address? Address { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}

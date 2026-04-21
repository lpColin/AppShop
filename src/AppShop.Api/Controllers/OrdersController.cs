using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AppShop.Api.Data;
using AppShop.Api.Models;
using System.Text.Json;

namespace AppShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;

    public OrdersController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    // GET: api/Orders?merchantId=1
    [HttpGet]
    public async Task<ActionResult<List<Order>>> GetOrders(int merchantId)
    {
        return await _context.Orders
            .Include(o => o.OrderItems)
            .Where(o => o.MerchantId == merchantId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    // GET: api/Orders/no/ORD20240101001
    [HttpGet("no/{orderNo}")]
    public async Task<ActionResult<Order>> GetOrderByNo(string orderNo)
    {
        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .Include(o => o.Address)
            .FirstOrDefaultAsync(o => o.OrderNo == orderNo);

        if (order == null)
        {
            return NotFound();
        }
        return order;
    }

    // POST: api/Orders
    [HttpPost]
    public async Task<ActionResult<Order>> CreateOrder([FromBody] CreateOrderRequest request)
    {
        var merchant = await _context.Merchants.FindAsync(request.MerchantId);
        if (merchant == null)
        {
            return BadRequest(new { message = "商家不存在" });
        }

        // 获取购物车商品
        var cartItems = await _context.CartItems
            .Include(c => c.Product)
            .Where(c => c.MerchantId == request.MerchantId)
            .ToListAsync();

        if (!cartItems.Any())
        {
            return BadRequest(new { message = "购物车为空" });
        }

        // 计算金额
        decimal totalAmount = cartItems.Sum(c => (c.Product?.Price ?? 0) * c.Quantity);
        decimal deliveryFee = 0;
        decimal actualAmount = totalAmount;

        if (request.DeliveryType == DeliveryType.Delivery)
        {
            deliveryFee = totalAmount >= merchant.FreeDeliveryThreshold ? 0 : merchant.DeliveryFee;
            actualAmount = totalAmount + deliveryFee;
        }

        // 创建订单
        var order = new Order
        {
            OrderNo = GenerateOrderNo(),
            MerchantId = request.MerchantId,
            Status = OrderStatus.Pending,
            DeliveryType = request.DeliveryType,
            TotalAmount = totalAmount,
            DeliveryFee = deliveryFee,
            ActualAmount = actualAmount,
            Remark = request.Remark
        };

        // 自提信息
        if (request.DeliveryType == DeliveryType.SelfPickup)
        {
            order.PickupName = request.PickupName;
            order.PickupPhone = request.PickupPhone;
        }

        // 配送信息
        if (request.DeliveryType == DeliveryType.Delivery)
        {
            var address = await _context.Addresses.FindAsync(request.AddressId);
            if (address != null)
            {
                order.AddressId = address.Id;
                order.DeliveryAddress = address.AddressText;
                order.DeliveryDoorNumber = address.DoorNumber;
                order.DeliveryContactName = address.ContactName;
                order.DeliveryContactPhone = address.ContactPhone;
            }
        }

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        // 创建订单明细
        foreach (var item in cartItems)
        {
            var orderItem = new OrderItem
            {
                OrderId = order.Id,
                ProductId = item.ProductId,
                ProductName = item.Product?.Name ?? "",
                ProductImage = GetFirstImageUrl(item.Product?.ImageUrl),
                UnitPrice = item.Product?.Price ?? 0,
                Quantity = item.Quantity,
                SubTotal = (item.Product?.Price ?? 0) * item.Quantity
            };
            _context.OrderItems.Add(orderItem);

            // 扣减库存
            if (item.Product != null)
            {
                item.Product.Stock -= item.Quantity;
            }
        }

        // 清空购物车
        _context.CartItems.RemoveRange(cartItems);

        await _context.SaveChangesAsync();

        // 加载订单明细
        await _context.Entry(order).Collection(o => o.OrderItems).LoadAsync();

        return order;
    }

    // PUT: api/Orders/1/pay
    [HttpPut("{id}/pay")]
    public async Task<ActionResult<Order>> PayOrder(int id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null)
        {
            return NotFound();
        }

        if (order.Status != OrderStatus.Pending)
        {
            return BadRequest(new { message = "订单状态不允许支付" });
        }

        order.Status = OrderStatus.Paid;
        order.PaidAt = DateTime.Now;

        await _context.SaveChangesAsync();
        return order;
    }

    // PUT: api/Orders/1/payment-screenshot
    [HttpPut("{id}/payment-screenshot")]
    public async Task<ActionResult<Order>> UploadPaymentScreenshot(int id, IFormFile file)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null)
        {
            return NotFound();
        }

        if (order.Status != OrderStatus.Pending)
        {
            return BadRequest(new { message = "订单状态不允许上传支付凭证" });
        }

        // 保存文件
        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        var filePath = Path.Combine(_env.ContentRootPath, "wwwroot", "uploads", fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        order.PaymentScreenshot = $"/uploads/{fileName}";
        await _context.SaveChangesAsync();

        return order;
    }

    // PUT: api/Orders/1/confirm-payment
    [HttpPut("{id}/confirm-payment")]
    public async Task<ActionResult<Order>> ConfirmPayment(int id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null)
        {
            return NotFound();
        }

        if (order.Status != OrderStatus.Pending)
        {
            return BadRequest(new { message = "订单状态不允许确认支付" });
        }

        if (string.IsNullOrEmpty(order.PaymentScreenshot))
        {
            return BadRequest(new { message = "请先上传支付凭证" });
        }

        order.Status = OrderStatus.Paid;
        order.PaidAt = DateTime.Now;

        await _context.SaveChangesAsync();
        return order;
    }

    // PUT: api/Orders/1/cancel
    [HttpPut("{id}/cancel")]
    public async Task<ActionResult<Order>> CancelOrder(int id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null)
        {
            return NotFound();
        }

        if (order.Status != OrderStatus.Pending)
        {
            return BadRequest(new { message = "订单状态不允许取消" });
        }

        order.Status = OrderStatus.Cancelled;

        // 恢复库存
        var orderItems = await _context.OrderItems.Where(oi => oi.OrderId == id).ToListAsync();
        foreach (var item in orderItems)
        {
            var product = await _context.Products.FindAsync(item.ProductId);
            if (product != null)
            {
                product.Stock += item.Quantity;
            }
        }

        await _context.SaveChangesAsync();
        return order;
    }

    // PUT: api/Orders/1/accept
    [HttpPut("{id}/accept")]
    public async Task<ActionResult<Order>> AcceptOrder(int id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null)
        {
            return NotFound();
        }

        if (order.Status != OrderStatus.Paid)
        {
            return BadRequest(new { message = "订单状态不允许接单" });
        }

        order.Status = OrderStatus.Accepted;
        await _context.SaveChangesAsync();
        return order;
    }

    // PUT: api/Orders/1/complete
    [HttpPut("{id}/complete")]
    public async Task<ActionResult<Order>> CompleteOrder(int id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null)
        {
            return NotFound();
        }

        order.Status = OrderStatus.Completed;
        order.CompletedAt = DateTime.Now;

        await _context.SaveChangesAsync();
        return order;
    }

    // DELETE: api/Orders/1
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteOrder(int id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null)
        {
            return NotFound();
        }

        // 删除订单明细
        var orderItems = await _context.OrderItems.Where(oi => oi.OrderId == id).ToListAsync();
        _context.OrderItems.RemoveRange(orderItems);

        // 删除订单
        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private string GenerateOrderNo()
    {
        return $"ORD{DateTime.Now:yyyyMMddHHmmss}{Random.Shared.Next(1000, 9999)}";
    }

    private static string? GetFirstImageUrl(string? imageUrlsStr)
    {
        if (string.IsNullOrEmpty(imageUrlsStr))
            return null;
        // Try JSON array first
        try
        {
            var urls = JsonSerializer.Deserialize<List<string>>(imageUrlsStr);
            if (urls != null && urls.Count > 0)
                return urls.First();
        }
        catch { }
        // Fallback to comma-separated
        if (imageUrlsStr.Contains(','))
            return imageUrlsStr.Split(',').FirstOrDefault();
        return imageUrlsStr;
    }
}

public class CreateOrderRequest
{
    public int MerchantId { get; set; }
    public DeliveryType DeliveryType { get; set; }
    public int? AddressId { get; set; }
    public string? PickupName { get; set; }
    public string? PickupPhone { get; set; }
    public string? Remark { get; set; }
}

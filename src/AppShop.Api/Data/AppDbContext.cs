using Microsoft.EntityFrameworkCore;
using AppShop.Api.Models;

namespace AppShop.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Merchant> Merchants { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<Address> Addresses { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Merchant
        modelBuilder.Entity<Merchant>(entity =>
        {
            entity.HasIndex(m => m.Name);
        });

        // Category
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasIndex(c => new { c.MerchantId, c.SortOrder });
        });

        // Product
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasIndex(p => new { p.MerchantId, p.IsOnline });
            entity.HasIndex(p => p.CategoryId);
        });

        // CartItem
        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.HasIndex(c => c.MerchantId);
            entity.HasIndex(c => c.ProductId);
        });

        // Order
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasIndex(o => o.OrderNo).IsUnique();
            entity.HasIndex(o => o.MerchantId);
            entity.HasIndex(o => o.Status);
        });

        // OrderItem
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasIndex(oi => oi.OrderId);
        });

        // Seed data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed Merchant
        modelBuilder.Entity<Merchant>().HasData(
            new Merchant
            {
                Id = 1,
                Name = "鲜果坊",
                Description = "专注新鲜水果，当日送达",
                Avatar = "https://picsum.photos/200?random=1",
                BackgroundImage = "https://picsum.photos/800/400?random=10",
                Phone = "138-0011-2233",
                Address = "深圳市南山区科技园南路88号",
                BusinessHours = "08:00 - 22:00",
                Notice = "新鲜水果，甜蜜生活",
                IsOpen = true,
                EnableSelfPickup = true,
                EnableDelivery = true,
                DeliveryFee = 5,
                FreeDeliveryThreshold = 29,
                DeliveryNote = "满29元免配送费，预计30分钟送达",
                SelfPickupNote = "支持到店自提，自提时间08:00-21:00"
            }
        );

        // Seed Categories
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, MerchantId = 1, Name = "饮用水", SortOrder = 1, IsEnabled = true },
            new Category { Id = 2, MerchantId = 1, Name = "茶饮", SortOrder = 2, IsEnabled = true },
            new Category { Id = 3, MerchantId = 1, Name = "咖啡饮料", SortOrder = 3, IsEnabled = true },
            new Category { Id = 4, MerchantId = 1, Name = "碳酸饮料", SortOrder = 4, IsEnabled = true },
            new Category { Id = 5, MerchantId = 1, Name = "果汁饮料", SortOrder = 5, IsEnabled = true },
            new Category { Id = 6, MerchantId = 1, Name = "功能饮料", SortOrder = 6, IsEnabled = true },
            new Category { Id = 7, MerchantId = 1, Name = "乳饮/酸奶", SortOrder = 7, IsEnabled = true },
            new Category { Id = 8, MerchantId = 1, Name = "维生素饮料", SortOrder = 8, IsEnabled = true },
            new Category { Id = 9, MerchantId = 1, Name = "凉茶", SortOrder = 9, IsEnabled = true },
            new Category { Id = 10, MerchantId = 1, Name = "方便速食", SortOrder = 10, IsEnabled = true },
            new Category { Id = 11, MerchantId = 1, Name = "糕点面包", SortOrder = 11, IsEnabled = true },
            new Category { Id = 12, MerchantId = 1, Name = "休闲零食", SortOrder = 12, IsEnabled = true },
            new Category { Id = 13, MerchantId = 1, Name = "肉卤零食", SortOrder = 13, IsEnabled = true },
            new Category { Id = 14, MerchantId = 1, Name = "其他", SortOrder = 14, IsEnabled = true }
        );

        // Seed Products
        modelBuilder.Entity<Product>().HasData(
            // 饮用水 (CategoryId=1)
            new Product { Id = 1, MerchantId = 1, CategoryId = 1, Name = "怡宝饮用纯净水555ml", Description = "24瓶/箱", Price = 3.0m, Stock = 51, IsOnline = true },
            new Product { Id = 2, MerchantId = 1, CategoryId = 1, Name = "景田百岁山饮用天然矿泉水570ML", Description = "24瓶/箱", Price = 4.0m, Stock = 100, IsOnline = true },
            // 茶饮 (CategoryId=2)
            new Product { Id = 3, MerchantId = 1, CategoryId = 2, Name = "三得利无糖茉莉乌龙茶饮500ML", Description = "15瓶/箱", Price = 5.0m, Stock = 58, IsOnline = true },
            new Product { Id = 4, MerchantId = 1, CategoryId = 2, Name = "怡宝低糖至本清润菊花茶450ML", Description = "15瓶/箱", Price = 4.0m, Stock = 5, IsOnline = true },
            new Product { Id = 5, MerchantId = 1, CategoryId = 2, Name = "元气森林元气自在水红豆薏米水500ML", Description = "15瓶/箱", Price = 5.0m, Stock = 21, IsOnline = true },
            new Product { Id = 6, MerchantId = 1, CategoryId = 2, Name = "元气森林冰茶冰爆柠檬450ML", Description = "15瓶/箱", Price = 5.0m, Stock = 60, IsOnline = true },
            new Product { Id = 7, MerchantId = 1, CategoryId = 2, Name = "农夫山泉东方树叶茉莉花500ML", Description = "15瓶/箱", Price = 4.0m, Stock = 38, IsOnline = true },
            new Product { Id = 8, MerchantId = 1, CategoryId = 2, Name = "农夫山泉π蜜桃乌龙茶500ML", Description = "15瓶/箱", Price = 5.0m, Stock = 70, IsOnline = true },
            new Product { Id = 9, MerchantId = 1, CategoryId = 2, Name = "统一绿茶茉莉味500ML", Description = "15瓶/箱", Price = 4.0m, Stock = 10, IsOnline = true },
            new Product { Id = 10, MerchantId = 1, CategoryId = 2, Name = "达利园绿茶系列青梅味500ML", Description = "15瓶/箱", Price = 4.0m, Stock = 180, IsOnline = true },
            new Product { Id = 11, MerchantId = 1, CategoryId = 2, Name = "康师傅茉莉清茶调味茶饮品500ML", Description = "15瓶/箱", Price = 4.0m, Stock = 11, IsOnline = true },
            new Product { Id = 12, MerchantId = 1, CategoryId = 2, Name = "康师傅冰红茶500ML", Description = "15瓶/箱", Price = 4.0m, Stock = 61, IsOnline = true },
            new Product { Id = 13, MerchantId = 1, CategoryId = 2, Name = "康师傅茶的传人凤凰单丛原味茶无糖500ML", Description = "15瓶/箱", Price = 5.0m, Stock = 1, IsOnline = true },
            new Product { Id = 14, MerchantId = 1, CategoryId = 2, Name = "果子熟了柚子乌龙茶饮料487ML", Description = "15瓶/箱", Price = 5.0m, Stock = 53, IsOnline = true },
            new Product { Id = 15, MerchantId = 1, CategoryId = 2, Name = "果子熟了栀栀乌龙乌龙茶饮品栀子花味500ML", Description = "15瓶/箱", Price = 5.0m, Stock = 46, IsOnline = true },
            new Product { Id = 16, MerchantId = 1, CategoryId = 2, Name = "盼盼桃桃乌龙低糖饮料500ML", Description = "15瓶/箱", Price = 4.0m, Stock = 10, IsOnline = true },
            // 咖啡饮料 (CategoryId=3)
            new Product { Id = 17, MerchantId = 1, CategoryId = 3, Name = "三得利趣拿铁咖啡310ML", Description = "24瓶/箱", Price = 6.0m, Stock = 58, IsOnline = true },
            new Product { Id = 18, MerchantId = 1, CategoryId = 3, Name = "东鹏大咖生椰拿铁低糖咖啡饮料330ML", Description = "24瓶/箱", Price = 6.0m, Stock = 20, IsOnline = true },
            new Product { Id = 19, MerchantId = 1, CategoryId = 3, Name = "星巴克选芝士奶香拿铁咖啡饮料270ML", Description = "15瓶/箱", Price = 8.0m, Stock = 11, IsOnline = true },
            // 碳酸饮料 (CategoryId=4)
            new Product { Id = 20, MerchantId = 1, CategoryId = 4, Name = "百事可乐330ml", Description = "24瓶/箱", Price = 3.0m, Stock = 58, IsOnline = true },
            new Product { Id = 21, MerchantId = 1, CategoryId = 4, Name = "百事可乐无糖摩登330ML", Description = "24瓶/箱", Price = 3.0m, Stock = 2, IsOnline = true },
            new Product { Id = 22, MerchantId = 1, CategoryId = 4, Name = "可口可乐摩登330ML", Description = "28瓶/箱", Price = 3.0m, Stock = 90, IsOnline = true },
            new Product { Id = 23, MerchantId = 1, CategoryId = 4, Name = "可口可乐雪碧摩登罐330ML", Description = "28瓶/箱", Price = 3.0m, Stock = 45, IsOnline = true },
            // 果汁饮料 (CategoryId=5)
            new Product { Id = 24, MerchantId = 1, CategoryId = 5, Name = "百事美年达橙味汽水330ML", Description = "24瓶/箱", Price = 3.0m, Stock = 31, IsOnline = true },
            new Product { Id = 25, MerchantId = 1, CategoryId = 5, Name = "统一鲜橙多450ML", Description = "15瓶/箱", Price = 4.0m, Stock = 30, IsOnline = true },
            new Product { Id = 26, MerchantId = 1, CategoryId = 5, Name = "康师傅每日C水晶葡萄310ML", Description = "24瓶/箱", Price = 4.0m, Stock = 10, IsOnline = true },
            new Product { Id = 27, MerchantId = 1, CategoryId = 5, Name = "果子熟了多多柠檬茶夏黑葡萄风味500ML", Description = "15瓶/箱", Price = 5.0m, Stock = 29, IsOnline = true },
            new Product { Id = 28, MerchantId = 1, CategoryId = 5, Name = "可口可乐美汁源颗粒橙450ML", Description = "24瓶/箱", Price = 5.0m, Stock = 53, IsOnline = true },
            new Product { Id = 29, MerchantId = 1, CategoryId = 5, Name = "F米奇果青年图鉴复合果汁饮料荔枝味310ML", Description = "24瓶/箱", Price = 5.0m, Stock = 29, IsOnline = true },
            new Product { Id = 30, MerchantId = 1, CategoryId = 5, Name = "今麦郞芒顿小镇青苹果水500ML", Description = "24瓶/箱", Price = 4.0m, Stock = 50, IsOnline = true },
            // 功能饮料 (CategoryId=6)
            new Product { Id = 31, MerchantId = 1, CategoryId = 6, Name = "元气森林外星人电解质水荔枝海盐口味500ML", Description = "15瓶/箱", Price = 5.0m, Stock = 15, IsOnline = true },
            new Product { Id = 32, MerchantId = 1, CategoryId = 6, Name = "元气森林外星人电解质水青柠口味500ML", Description = "15瓶/箱", Price = 5.0m, Stock = 15, IsOnline = true },
            new Product { Id = 33, MerchantId = 1, CategoryId = 6, Name = "东鹏特饮维生素功能饮料500ML", Description = "24瓶/箱", Price = 5.0m, Stock = 105, IsOnline = true },
            new Product { Id = 34, MerchantId = 1, CategoryId = 6, Name = "东鹏补水啦电解质饮料清爽西柚味555ML", Description = "24瓶/箱", Price = 4.0m, Stock = 36, IsOnline = true },
            new Product { Id = 35, MerchantId = 1, CategoryId = 6, Name = "达利园乐虎功能饮料380ML", Description = "15瓶/箱", Price = 5.0m, Stock = 68, IsOnline = true },
            new Product { Id = 36, MerchantId = 1, CategoryId = 6, Name = "农夫山泉尖叫纤维型饮料550ML", Description = "15瓶/箱", Price = 5.0m, Stock = 10, IsOnline = true },
            new Product { Id = 37, MerchantId = 1, CategoryId = 6, Name = "农夫山泉尖叫多肽型饮料550ML", Description = "15瓶/箱", Price = 5.0m, Stock = 10, IsOnline = true },
            new Product { Id = 38, MerchantId = 1, CategoryId = 6, Name = "东鹏港式奶茶原味500ML", Description = "24瓶/箱", Price = 5.0m, Stock = 20, IsOnline = true },
            new Product { Id = 39, MerchantId = 1, CategoryId = 6, Name = "红牛维生素风味饮料250ML", Description = "24瓶/箱", Price = 6.0m, Stock = 10, IsOnline = true },
            new Product { Id = 40, MerchantId = 1, CategoryId = 6, Name = "红牛维生素牛磺酸饮料250ML", Description = "24瓶/箱", Price = 6.0m, Stock = 50, IsOnline = true },
            new Product { Id = 41, MerchantId = 1, CategoryId = 6, Name = "东鹏特饮金罐250ML", Description = "24瓶/箱", Price = 4.0m, Stock = 20, IsOnline = true },
            // 乳饮/酸奶 (CategoryId=7)
            new Product { Id = 42, MerchantId = 1, CategoryId = 7, Name = "康师傅全乳酸菌饮品原味380ML", Description = "15瓶/箱", Price = 4.0m, Stock = 98, IsOnline = true },
            new Product { Id = 43, MerchantId = 1, CategoryId = 7, Name = "盼盼生榨椰子汁500ML", Description = "15瓶/箱", Price = 5.0m, Stock = 11, IsOnline = true },
            new Product { Id = 44, MerchantId = 1, CategoryId = 7, Name = "盼盼在益起乳酸菌经典原味338ML", Description = "12个/箱", Price = 4.0m, Stock = 13, IsOnline = true },
            new Product { Id = 45, MerchantId = 1, CategoryId = 7, Name = "娃哈哈AD钙奶饮料450ML", Description = "15瓶/箱", Price = 4.0m, Stock = 4, IsOnline = true },
            // 维生素饮料 (CategoryId=8)
            new Product { Id = 46, MerchantId = 1, CategoryId = 8, Name = "脉动维生素饮料青柠味600ML", Description = "15瓶/箱", Price = 6.0m, Stock = 61, IsOnline = true },
            new Product { Id = 47, MerchantId = 1, CategoryId = 8, Name = "脉动维生素饮料桃子味600ML", Description = "15瓶/箱", Price = 6.0m, Stock = 15, IsOnline = true },
            // 凉茶 (CategoryId=9)
            new Product { Id = 48, MerchantId = 1, CategoryId = 9, Name = "王老吉凉茶罐装310ML", Description = "24瓶/箱", Price = 4.0m, Stock = 10, IsOnline = true },
            // 方便速食 (CategoryId=10)
            new Product { Id = 49, MerchantId = 1, CategoryId = 10, Name = "统一来一桶老坛酸菜牛肉面香辣味120g/Y", Description = "12桶/箱", Price = 5.0m, Stock = 14, IsOnline = true },
            new Product { Id = 50, MerchantId = 1, CategoryId = 10, Name = "统一来一桶红烧牛肉面103G-Y", Description = "12桶/箱", Price = 5.0m, Stock = 14, IsOnline = true },
            new Product { Id = 51, MerchantId = 1, CategoryId = 10, Name = "白象大辣娇常规拌面辣条拌面香辣味122G", Description = "12个/箱", Price = 3.0m, Stock = 1, IsOnline = true },
            new Product { Id = 52, MerchantId = 1, CategoryId = 10, Name = "白象面饼120系列红烧牛肉面140G（原多半桶）", Description = "12个/箱", Price = 3.0m, Stock = 5, IsOnline = true },
            new Product { Id = 53, MerchantId = 1, CategoryId = 10, Name = "白象面饼120系列香辣牛肉面140G（原多半桶）", Description = "12个/箱", Price = 3.0m, Stock = 5, IsOnline = true },
            new Product { Id = 54, MerchantId = 1, CategoryId = 10, Name = "白象汤好喝老母鸡高汤面111G", Description = "12个/箱", Price = 3.0m, Stock = 5, IsOnline = true },
            new Product { Id = 55, MerchantId = 1, CategoryId = 10, Name = "阿宽红油面皮干拌红油酸辣味136G", Description = "12个/箱", Price = 5.0m, Stock = 1, IsOnline = true },
            // 糕点面包 (CategoryId=11)
            new Product { Id = 56, MerchantId = 1, CategoryId = 11, Name = "佐滋岩烧海苔肉松蛋糕80g", Description = "24个/箱", Price = 5.0m, Stock = 9, IsOnline = true },
            new Product { Id = 57, MerchantId = 1, CategoryId = 11, Name = "沫小言日式红豆面包90g", Description = "30个/箱", Price = 4.0m, Stock = 1, IsOnline = true },
            new Product { Id = 58, MerchantId = 1, CategoryId = 11, Name = "阿华田鲜尝厚买魔立方糕点60G", Description = "32个/箱", Price = 4.0m, Stock = 1, IsOnline = true },
            new Product { Id = 59, MerchantId = 1, CategoryId = 11, Name = "然利手工瑞士卷蛋糕85G", Description = "24个/箱", Price = 5.0m, Stock = 18, IsOnline = true },
            new Product { Id = 60, MerchantId = 1, CategoryId = 11, Name = "赵小艾瑞士卷蛋糕原味80G", Description = "40个/箱", Price = 5.0m, Stock = 5, IsOnline = true },
            new Product { Id = 61, MerchantId = 1, CategoryId = 11, Name = "凯利来丹麦卡肉松面包92G", Description = "30个/箱", Price = 5.0m, Stock = 3, IsOnline = true },
            new Product { Id = 62, MerchantId = 1, CategoryId = 11, Name = "福佳香肉松披萨面包85G", Description = "24瓶/箱", Price = 5.0m, Stock = 2, IsOnline = true },
            // 休闲零食 (CategoryId=12)
            new Product { Id = 63, MerchantId = 1, CategoryId = 12, Name = "森吧网红辣条65g", Description = "100个/箱", Price = 2.0m, Stock = 18, IsOnline = true },
            new Product { Id = 64, MerchantId = 1, CategoryId = 12, Name = "笋小样山椒脆笋100g", Description = "50个/箱", Price = 3.0m, Stock = 1, IsOnline = true },
            new Product { Id = 65, MerchantId = 1, CategoryId = 12, Name = "来一口多味花生香辣味65G", Description = "40个/箱", Price = 3.0m, Stock = 20, IsOnline = true },
            new Product { Id = 66, MerchantId = 1, CategoryId = 12, Name = "上好佳醇脆薯片烤肉口味40G", Description = "24个/箱", Price = 3.0m, Stock = 3, IsOnline = true },
            new Product { Id = 67, MerchantId = 1, CategoryId = 12, Name = "好巴食南溪豆干酱香麻辣味80G", Description = "30个/箱", Price = 4.0m, Stock = 6, IsOnline = true },
            new Product { Id = 68, MerchantId = 1, CategoryId = 12, Name = "品品牛脆脆川式香辣味40G", Description = "120个/箱", Price = 3.0m, Stock = 1, IsOnline = true },
            // 肉卤零食 (CategoryId=13)
            new Product { Id = 69, MerchantId = 1, CategoryId = 13, Name = "袋鼠先生原味鸡胸肉奥尔良味45g", Description = "80个/箱", Price = 5.0m, Stock = 1, IsOnline = true },
            new Product { Id = 70, MerchantId = 1, CategoryId = 13, Name = "豫竹脆司令香脆面奥尔良鸡翅味53g", Description = "40个/箱", Price = 3.0m, Stock = 68, IsOnline = true },
            new Product { Id = 71, MerchantId = 1, CategoryId = 13, Name = "金锣脆脆肠爽脆香辣味115G", Description = "40个/箱", Price = 4.0m, Stock = 25, IsOnline = true },
            new Product { Id = 72, MerchantId = 1, CategoryId = 13, Name = "潘岭香辣鸡翅根50G", Description = "150个/箱", Price = 5.0m, Stock = 4, IsOnline = true },
            new Product { Id = 73, MerchantId = 1, CategoryId = 13, Name = "登荣麻酱鸡麻酱香味32G", Description = "120个/箱", Price = 3.0m, Stock = 5, IsOnline = true },
            new Product { Id = 74, MerchantId = 1, CategoryId = 13, Name = "咚咚蛋定无壳鹌鹑蛋香卤味70G", Description = "60个/箱", Price = 4.0m, Stock = 12, IsOnline = true },
            new Product { Id = 75, MerchantId = 1, CategoryId = 13, Name = "金磨坊台式烤肉枣香香辣味90g", Description = "40个/箱", Price = 3.0m, Stock = 2, IsOnline = true },
            new Product { Id = 76, MerchantId = 1, CategoryId = 13, Name = "金磨坊台式烤肉枣香辣味90g", Description = "40个/箱", Price = 3.0m, Stock = 22, IsOnline = true },
            // 其他 (CategoryId=14)
            new Product { Id = 77, MerchantId = 1, CategoryId = 13, Name = "桂青源大个卤蛋40g", Description = "150个/箱", Price = 3.0m, Stock = 9, IsOnline = true },
            new Product { Id = 78, MerchantId = 1, CategoryId = 12, Name = "法丽兹酸奶巧克力曲奇70G", Description = "36个/箱", Price = 5.0m, Stock = 8, IsOnline = true }
        );

        // Seed Address
        modelBuilder.Entity<Address>().HasData(
            new Address
            {
                Id = 1,
                ContactName = "张三",
                ContactPhone = "138-1234-5678",
                AddressText = "广东省深圳市南山区",
                DoorNumber = "科技园A座1001",
                IsDefault = true
            }
        );
    }
}

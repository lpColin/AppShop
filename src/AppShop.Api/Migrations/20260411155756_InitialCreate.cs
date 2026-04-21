using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AppShop.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Addresses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ContactName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    ContactPhone = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    AddressText = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    DoorNumber = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    IsDefault = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Addresses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Merchants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Avatar = table.Column<string>(type: "TEXT", maxLength: 255, nullable: true),
                    BackgroundImage = table.Column<string>(type: "TEXT", maxLength: 255, nullable: true),
                    Phone = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Address = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    BusinessHours = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Notice = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    IsOpen = table.Column<bool>(type: "INTEGER", nullable: false),
                    EnableSelfPickup = table.Column<bool>(type: "INTEGER", nullable: false),
                    EnableDelivery = table.Column<bool>(type: "INTEGER", nullable: false),
                    DeliveryFee = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    FreeDeliveryThreshold = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    DeliveryNote = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    SelfPickupNote = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Merchants", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MerchantId = table.Column<int>(type: "INTEGER", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                    IsEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Categories_Merchants_MerchantId",
                        column: x => x.MerchantId,
                        principalTable: "Merchants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OrderNo = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    MerchantId = table.Column<int>(type: "INTEGER", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    DeliveryType = table.Column<int>(type: "INTEGER", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    DeliveryFee = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    ActualAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    PickupName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    PickupPhone = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    AddressId = table.Column<int>(type: "INTEGER", nullable: true),
                    DeliveryAddress = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    DeliveryDoorNumber = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    DeliveryContactName = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    DeliveryContactPhone = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    Remark = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    PaidAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Addresses_AddressId",
                        column: x => x.AddressId,
                        principalTable: "Addresses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Orders_Merchants_MerchantId",
                        column: x => x.MerchantId,
                        principalTable: "Merchants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MerchantId = table.Column<int>(type: "INTEGER", nullable: false),
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    ImageUrl = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    OriginalPrice = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Stock = table.Column<int>(type: "INTEGER", nullable: false),
                    Tags = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    IsOnline = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Products_Merchants_MerchantId",
                        column: x => x.MerchantId,
                        principalTable: "Merchants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CartItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MerchantId = table.Column<int>(type: "INTEGER", nullable: false),
                    ProductId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CartItems_Merchants_MerchantId",
                        column: x => x.MerchantId,
                        principalTable: "Merchants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CartItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OrderId = table.Column<int>(type: "INTEGER", nullable: false),
                    ProductId = table.Column<int>(type: "INTEGER", nullable: false),
                    ProductName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    ProductImage = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    UnitPrice = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    SubTotal = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Addresses",
                columns: new[] { "Id", "AddressText", "ContactName", "ContactPhone", "CreatedAt", "DoorNumber", "IsDefault" },
                values: new object[] { 1, "广东省深圳市南山区", "张三", "138-1234-5678", new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(4003), "科技园A座1001", true });

            migrationBuilder.InsertData(
                table: "Merchants",
                columns: new[] { "Id", "Address", "Avatar", "BackgroundImage", "BusinessHours", "CreatedAt", "DeliveryFee", "DeliveryNote", "Description", "EnableDelivery", "EnableSelfPickup", "FreeDeliveryThreshold", "IsOpen", "Name", "Notice", "Phone", "SelfPickupNote", "UpdatedAt" },
                values: new object[] { 1, "深圳市南山区科技园南路88号", "https://picsum.photos/200?random=1", "https://picsum.photos/800/400?random=10", "08:00 - 22:00", new DateTime(2026, 4, 11, 23, 57, 55, 931, DateTimeKind.Local).AddTicks(8484), 5m, "满29元免配送费，预计30分钟送达", "专注新鲜水果，当日送达", true, true, 29m, true, "鲜果坊", "新鲜水果，甜蜜生活", "138-0011-2233", "支持到店自提，自提时间08:00-21:00", new DateTime(2026, 4, 11, 23, 57, 55, 933, DateTimeKind.Local).AddTicks(5471) });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedAt", "IsEnabled", "MerchantId", "Name", "SortOrder" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 4, 11, 23, 57, 55, 934, DateTimeKind.Local).AddTicks(7581), true, 1, "饮用水", 1 },
                    { 2, new DateTime(2026, 4, 11, 23, 57, 55, 934, DateTimeKind.Local).AddTicks(9184), true, 1, "茶饮", 2 },
                    { 3, new DateTime(2026, 4, 11, 23, 57, 55, 934, DateTimeKind.Local).AddTicks(9189), true, 1, "咖啡饮料", 3 },
                    { 4, new DateTime(2026, 4, 11, 23, 57, 55, 934, DateTimeKind.Local).AddTicks(9190), true, 1, "碳酸饮料", 4 },
                    { 5, new DateTime(2026, 4, 11, 23, 57, 55, 934, DateTimeKind.Local).AddTicks(9193), true, 1, "果汁饮料", 5 },
                    { 6, new DateTime(2026, 4, 11, 23, 57, 55, 934, DateTimeKind.Local).AddTicks(9194), true, 1, "功能饮料", 6 },
                    { 7, new DateTime(2026, 4, 11, 23, 57, 55, 934, DateTimeKind.Local).AddTicks(9195), true, 1, "乳饮/酸奶", 7 },
                    { 8, new DateTime(2026, 4, 11, 23, 57, 55, 934, DateTimeKind.Local).AddTicks(9212), true, 1, "维生素饮料", 8 },
                    { 9, new DateTime(2026, 4, 11, 23, 57, 55, 934, DateTimeKind.Local).AddTicks(9213), true, 1, "凉茶", 9 },
                    { 10, new DateTime(2026, 4, 11, 23, 57, 55, 934, DateTimeKind.Local).AddTicks(9214), true, 1, "方便速食", 10 },
                    { 11, new DateTime(2026, 4, 11, 23, 57, 55, 934, DateTimeKind.Local).AddTicks(9215), true, 1, "糕点面包", 11 },
                    { 12, new DateTime(2026, 4, 11, 23, 57, 55, 934, DateTimeKind.Local).AddTicks(9216), true, 1, "休闲零食", 12 },
                    { 13, new DateTime(2026, 4, 11, 23, 57, 55, 934, DateTimeKind.Local).AddTicks(9217), true, 1, "肉卤零食", 13 },
                    { 14, new DateTime(2026, 4, 11, 23, 57, 55, 934, DateTimeKind.Local).AddTicks(9219), true, 1, "其他", 14 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "Description", "ImageUrl", "IsOnline", "MerchantId", "Name", "OriginalPrice", "Price", "Stock", "Tags", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(342), "24瓶/箱", null, true, 1, "怡宝饮用纯净水555ml", null, 3.0m, 51, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(345) },
                    { 2, 1, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2853), "24瓶/箱", null, true, 1, "景田百岁山饮用天然矿泉水570ML", null, 4.0m, 100, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2855) },
                    { 3, 2, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2860), "15瓶/箱", null, true, 1, "三得利无糖茉莉乌龙茶饮500ML", null, 5.0m, 58, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2861) },
                    { 4, 2, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2863), "15瓶/箱", null, true, 1, "怡宝低糖至本清润菊花茶450ML", null, 4.0m, 5, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2863) },
                    { 5, 2, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2865), "15瓶/箱", null, true, 1, "元气森林元气自在水红豆薏米水500ML", null, 5.0m, 21, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2865) },
                    { 6, 2, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2867), "15瓶/箱", null, true, 1, "元气森林冰茶冰爆柠檬450ML", null, 5.0m, 60, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2868) },
                    { 7, 2, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2869), "15瓶/箱", null, true, 1, "农夫山泉东方树叶茉莉花500ML", null, 4.0m, 38, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2870) },
                    { 8, 2, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2872), "15瓶/箱", null, true, 1, "农夫山泉π蜜桃乌龙茶500ML", null, 5.0m, 70, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2872) },
                    { 9, 2, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2890), "15瓶/箱", null, true, 1, "统一绿茶茉莉味500ML", null, 4.0m, 10, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2890) },
                    { 10, 2, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2892), "15瓶/箱", null, true, 1, "达利园绿茶系列青梅味500ML", null, 4.0m, 180, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2892) },
                    { 11, 2, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2894), "15瓶/箱", null, true, 1, "康师傅茉莉清茶调味茶饮品500ML", null, 4.0m, 11, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2895) },
                    { 12, 2, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2896), "15瓶/箱", null, true, 1, "康师傅冰红茶500ML", null, 4.0m, 61, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2897) },
                    { 13, 2, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2899), "15瓶/箱", null, true, 1, "康师傅茶的传人凤凰单丛原味茶无糖500ML", null, 5.0m, 1, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2899) },
                    { 14, 2, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2901), "15瓶/箱", null, true, 1, "果子熟了柚子乌龙茶饮料487ML", null, 5.0m, 53, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2902) },
                    { 15, 2, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2904), "15瓶/箱", null, true, 1, "果子熟了栀栀乌龙乌龙茶饮品栀子花味500ML", null, 5.0m, 46, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2904) },
                    { 16, 2, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2906), "15瓶/箱", null, true, 1, "盼盼桃桃乌龙低糖饮料500ML", null, 4.0m, 10, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2906) },
                    { 17, 3, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2908), "24瓶/箱", null, true, 1, "三得利趣拿铁咖啡310ML", null, 6.0m, 58, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2908) },
                    { 18, 3, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2910), "24瓶/箱", null, true, 1, "东鹏大咖生椰拿铁低糖咖啡饮料330ML", null, 6.0m, 20, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2911) },
                    { 19, 3, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2912), "15瓶/箱", null, true, 1, "星巴克选芝士奶香拿铁咖啡饮料270ML", null, 8.0m, 11, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2913) },
                    { 20, 4, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2914), "24瓶/箱", null, true, 1, "百事可乐330ml", null, 3.0m, 58, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2915) },
                    { 21, 4, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2925), "24瓶/箱", null, true, 1, "百事可乐无糖摩登330ML", null, 3.0m, 2, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2926) },
                    { 22, 4, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2927), "28瓶/箱", null, true, 1, "可口可乐摩登330ML", null, 3.0m, 90, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2928) },
                    { 23, 4, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2930), "28瓶/箱", null, true, 1, "可口可乐雪碧摩登罐330ML", null, 3.0m, 45, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2930) },
                    { 24, 5, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2932), "24瓶/箱", null, true, 1, "百事美年达橙味汽水330ML", null, 3.0m, 31, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2932) },
                    { 25, 5, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2934), "15瓶/箱", null, true, 1, "统一鲜橙多450ML", null, 4.0m, 30, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2934) },
                    { 26, 5, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2936), "24瓶/箱", null, true, 1, "康师傅每日C水晶葡萄310ML", null, 4.0m, 10, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2937) },
                    { 27, 5, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2938), "15瓶/箱", null, true, 1, "果子熟了多多柠檬茶夏黑葡萄风味500ML", null, 5.0m, 29, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2939) },
                    { 28, 5, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2940), "24瓶/箱", null, true, 1, "可口可乐美汁源颗粒橙450ML", null, 5.0m, 53, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2941) },
                    { 29, 5, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2943), "24瓶/箱", null, true, 1, "F米奇果青年图鉴复合果汁饮料荔枝味310ML", null, 5.0m, 29, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2943) },
                    { 30, 5, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2945), "24瓶/箱", null, true, 1, "今麦郞芒顿小镇青苹果水500ML", null, 4.0m, 50, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2945) },
                    { 31, 6, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2947), "15瓶/箱", null, true, 1, "元气森林外星人电解质水荔枝海盐口味500ML", null, 5.0m, 15, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2947) },
                    { 32, 6, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2949), "15瓶/箱", null, true, 1, "元气森林外星人电解质水青柠口味500ML", null, 5.0m, 15, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2950) },
                    { 33, 6, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2960), "24瓶/箱", null, true, 1, "东鹏特饮维生素功能饮料500ML", null, 5.0m, 105, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2960) },
                    { 34, 6, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2962), "24瓶/箱", null, true, 1, "东鹏补水啦电解质饮料清爽西柚味555ML", null, 4.0m, 36, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2962) },
                    { 35, 6, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2964), "15瓶/箱", null, true, 1, "达利园乐虎功能饮料380ML", null, 5.0m, 68, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2965) },
                    { 36, 6, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2966), "15瓶/箱", null, true, 1, "农夫山泉尖叫纤维型饮料550ML", null, 5.0m, 10, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2967) },
                    { 37, 6, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2979), "15瓶/箱", null, true, 1, "农夫山泉尖叫多肽型饮料550ML", null, 5.0m, 10, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2979) },
                    { 38, 6, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2981), "24瓶/箱", null, true, 1, "东鹏港式奶茶原味500ML", null, 5.0m, 20, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2981) },
                    { 39, 6, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2983), "24瓶/箱", null, true, 1, "红牛维生素风味饮料250ML", null, 6.0m, 10, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2983) },
                    { 40, 6, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2985), "24瓶/箱", null, true, 1, "红牛维生素牛磺酸饮料250ML", null, 6.0m, 50, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2986) },
                    { 41, 6, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2987), "24瓶/箱", null, true, 1, "东鹏特饮金罐250ML", null, 4.0m, 20, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2988) },
                    { 42, 7, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2990), "15瓶/箱", null, true, 1, "康师傅全乳酸菌饮品原味380ML", null, 4.0m, 98, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2990) },
                    { 43, 7, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2992), "15瓶/箱", null, true, 1, "盼盼生榨椰子汁500ML", null, 5.0m, 11, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(2992) },
                    { 44, 7, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3003), "12个/箱", null, true, 1, "盼盼在益起乳酸菌经典原味338ML", null, 4.0m, 13, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3004) },
                    { 45, 7, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3006), "15瓶/箱", null, true, 1, "娃哈哈AD钙奶饮料450ML", null, 4.0m, 4, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3006) },
                    { 46, 8, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3008), "15瓶/箱", null, true, 1, "脉动维生素饮料青柠味600ML", null, 6.0m, 61, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3008) },
                    { 47, 8, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3010), "15瓶/箱", null, true, 1, "脉动维生素饮料桃子味600ML", null, 6.0m, 15, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3010) },
                    { 48, 9, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3012), "24瓶/箱", null, true, 1, "王老吉凉茶罐装310ML", null, 4.0m, 10, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3013) },
                    { 49, 10, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3016), "12桶/箱", null, true, 1, "统一来一桶老坛酸菜牛肉面香辣味120g/Y", null, 5.0m, 14, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3016) },
                    { 50, 10, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3018), "12桶/箱", null, true, 1, "统一来一桶红烧牛肉面103G-Y", null, 5.0m, 14, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3019) },
                    { 51, 10, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3020), "12个/箱", null, true, 1, "白象大辣娇常规拌面辣条拌面香辣味122G", null, 3.0m, 1, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3021) },
                    { 52, 10, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3023), "12个/箱", null, true, 1, "白象面饼120系列红烧牛肉面140G（原多半桶）", null, 3.0m, 5, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3023) },
                    { 53, 10, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3025), "12个/箱", null, true, 1, "白象面饼120系列香辣牛肉面140G（原多半桶）", null, 3.0m, 5, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3025) },
                    { 54, 10, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3027), "12个/箱", null, true, 1, "白象汤好喝老母鸡高汤面111G", null, 3.0m, 5, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3027) },
                    { 55, 10, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3029), "12个/箱", null, true, 1, "阿宽红油面皮干拌红油酸辣味136G", null, 5.0m, 1, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3029) },
                    { 56, 11, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3040), "24个/箱", null, true, 1, "佐滋岩烧海苔肉松蛋糕80g", null, 5.0m, 9, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3040) },
                    { 57, 11, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3042), "30个/箱", null, true, 1, "沫小言日式红豆面包90g", null, 4.0m, 1, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3042) },
                    { 58, 11, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3044), "32个/箱", null, true, 1, "阿华田鲜尝厚买魔立方糕点60G", null, 4.0m, 1, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3045) },
                    { 59, 11, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3046), "24个/箱", null, true, 1, "然利手工瑞士卷蛋糕85G", null, 5.0m, 18, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3047) },
                    { 60, 11, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3049), "40个/箱", null, true, 1, "赵小艾瑞士卷蛋糕原味80G", null, 5.0m, 5, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3049) },
                    { 61, 11, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3051), "30个/箱", null, true, 1, "凯利来丹麦卡肉松面包92G", null, 5.0m, 3, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3051) },
                    { 62, 11, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3053), "24瓶/箱", null, true, 1, "福佳香肉松披萨面包85G", null, 5.0m, 2, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3053) },
                    { 63, 12, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3055), "100个/箱", null, true, 1, "森吧网红辣条65g", null, 2.0m, 18, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3055) },
                    { 64, 12, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3057), "50个/箱", null, true, 1, "笋小样山椒脆笋100g", null, 3.0m, 1, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3058) },
                    { 65, 12, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3059), "40个/箱", null, true, 1, "来一口多味花生香辣味65G", null, 3.0m, 20, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3060) },
                    { 66, 12, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3061), "24个/箱", null, true, 1, "上好佳醇脆薯片烤肉口味40G", null, 3.0m, 3, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3062) },
                    { 67, 12, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3064), "30个/箱", null, true, 1, "好巴食南溪豆干酱香麻辣味80G", null, 4.0m, 6, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3064) },
                    { 68, 12, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3075), "120个/箱", null, true, 1, "品品牛脆脆川式香辣味40G", null, 3.0m, 1, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3075) },
                    { 69, 13, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3077), "80个/箱", null, true, 1, "袋鼠先生原味鸡胸肉奥尔良味45g", null, 5.0m, 1, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3077) },
                    { 70, 13, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3079), "40个/箱", null, true, 1, "豫竹脆司令香脆面奥尔良鸡翅味53g", null, 3.0m, 68, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3079) },
                    { 71, 13, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3081), "40个/箱", null, true, 1, "金锣脆脆肠爽脆香辣味115G", null, 4.0m, 25, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3081) },
                    { 72, 13, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3083), "150个/箱", null, true, 1, "潘岭香辣鸡翅根50G", null, 5.0m, 4, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3084) },
                    { 73, 13, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3097), "120个/箱", null, true, 1, "登荣麻酱鸡麻酱香味32G", null, 3.0m, 5, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3097) },
                    { 74, 13, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3099), "60个/箱", null, true, 1, "咚咚蛋定无壳鹌鹑蛋香卤味70G", null, 4.0m, 12, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3100) },
                    { 75, 13, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3102), "40个/箱", null, true, 1, "金磨坊台式烤肉枣香香辣味90g", null, 3.0m, 2, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3102) },
                    { 76, 13, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3104), "40个/箱", null, true, 1, "金磨坊台式烤肉枣香辣味90g", null, 3.0m, 22, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3104) },
                    { 77, 13, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3106), "150个/箱", null, true, 1, "桂青源大个卤蛋40g", null, 3.0m, 9, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3106) },
                    { 78, 12, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3108), "36个/箱", null, true, 1, "法丽兹酸奶巧克力曲奇70G", null, 5.0m, 8, null, new DateTime(2026, 4, 11, 23, 57, 55, 935, DateTimeKind.Local).AddTicks(3108) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_MerchantId",
                table: "CartItems",
                column: "MerchantId");

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_ProductId",
                table: "CartItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_MerchantId_SortOrder",
                table: "Categories",
                columns: new[] { "MerchantId", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_Merchants_Name",
                table: "Merchants",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_ProductId",
                table: "OrderItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_AddressId",
                table: "Orders",
                column: "AddressId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_MerchantId",
                table: "Orders",
                column: "MerchantId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderNo",
                table: "Orders",
                column: "OrderNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_Status",
                table: "Orders",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_MerchantId_IsOnline",
                table: "Products",
                columns: new[] { "MerchantId", "IsOnline" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CartItems");

            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Addresses");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Merchants");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ASM_FOOD.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Combos",
                columns: table => new
                {
                    ComboId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DiscountPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ValidFrom = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ValidTo = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Combos", x => x.ComboId);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<int>(type: "int", maxLength: 20, nullable: false),
                    DeliveryAddress = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    Theme = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ComboProducts",
                columns: table => new
                {
                    ComboId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComboProducts", x => new { x.ComboId, x.ProductId });
                    table.ForeignKey(
                        name: "FK_ComboProducts_Combos_ComboId",
                        column: x => x.ComboId,
                        principalTable: "Combos",
                        principalColumn: "ComboId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ComboProducts_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SubTotal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "Description", "ImageUrl", "IsActive", "Name" },
                values: new object[,]
                {
                    { 1, "Delicious burgers with premium ingredients", "/images/categories/burgers.jpg", true, "Burgers" },
                    { 2, "Hot and fresh pizzas with various toppings", "/images/categories/pizza.jpg", true, "Pizza" },
                    { 3, "Fresh sandwiches and wraps", "/images/categories/sandwiches.jpg", true, "Sandwiches" },
                    { 4, "Refreshing drinks and smoothies", "/images/categories/beverages.jpg", true, "Beverages" },
                    { 5, "Sweet treats and ice cream", "/images/categories/desserts.jpg", true, "Desserts" },
                    { 6, "Fries, nuggets, and side dishes", "/images/categories/sides.jpg", true, "Sides" },
                    { 7, "Morning specials and breakfast items", "/images/categories/breakfast.jpg", true, "Breakfast" }
                });

            migrationBuilder.InsertData(
                table: "Combos",
                columns: new[] { "ComboId", "Description", "DiscountPrice", "ImageUrl", "IsActive", "Name", "ValidFrom", "ValidTo" },
                values: new object[,]
                {
                    { 1, "Classic Burger + Fries + Drink", 11.99m, "/images/combos/combo1.jpg", true, "Classic Burger Meal", new DateTime(2026, 1, 17, 22, 47, 30, 853, DateTimeKind.Local).AddTicks(4762), new DateTime(2026, 4, 17, 22, 47, 30, 856, DateTimeKind.Local).AddTicks(4856) },
                    { 2, "Large Pizza + 2 Beverages + Dessert", 19.99m, "/images/combos/combo2.jpg", true, "Pizza Party Deal", new DateTime(2026, 1, 17, 22, 47, 30, 856, DateTimeKind.Local).AddTicks(6309), new DateTime(2026, 3, 18, 22, 47, 30, 856, DateTimeKind.Local).AddTicks(6314) },
                    { 3, "2 Burgers + 2 Pizzas + 4 Drinks + 2 Sides", 39.99m, "/images/combos/combo3.jpg", true, "Family Feast", new DateTime(2026, 1, 17, 22, 47, 30, 856, DateTimeKind.Local).AddTicks(6324), new DateTime(2026, 5, 17, 22, 47, 30, 856, DateTimeKind.Local).AddTicks(6325) },
                    { 4, "Breakfast Burrito + Pancakes + Coffee", 14.99m, "/images/combos/combo4.jpg", true, "Breakfast Special", new DateTime(2026, 1, 17, 22, 47, 30, 856, DateTimeKind.Local).AddTicks(6328), new DateTime(2026, 2, 16, 22, 47, 30, 856, DateTimeKind.Local).AddTicks(6329) },
                    { 5, "Veggie Burger + Salad + Smoothie", 13.49m, "/images/combos/combo5.jpg", true, "Healthy Choice Combo", new DateTime(2026, 1, 17, 22, 47, 30, 856, DateTimeKind.Local).AddTicks(6332), new DateTime(2026, 4, 17, 22, 47, 30, 856, DateTimeKind.Local).AddTicks(6333) }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "CategoryId", "Description", "ImageUrl", "IsActive", "Name", "Price", "Stock", "Theme" },
                values: new object[,]
                {
                    { 1, 1, "Juicy beef patty with lettuce, tomato, and special sauce", "/images/products/burger1.jpg", true, "Classic Beef Burger", 8.99m, 100, "Classic" },
                    { 2, 1, "Crispy chicken with spicy mayo and jalapeños", "/images/products/burger2.jpg", true, "Spicy Chicken Burger", 9.49m, 80, "Spicy" },
                    { 3, 1, "Plant-based patty with fresh vegetables", "/images/products/burger3.jpg", true, "Veggie Deluxe Burger", 8.49m, 60, "Vegetarian" },
                    { 4, 1, "Premium angus beef with caramelized onions and cheese", "/images/products/burger4.jpg", true, "Premium Angus Burger", 12.99m, 50, "Premium" },
                    { 5, 2, "Classic tomato sauce, mozzarella, and basil", "/images/products/pizza1.jpg", true, "Margherita Pizza", 11.99m, 70, "Classic" },
                    { 6, 2, "Loaded with pepperoni and extra cheese", "/images/products/pizza2.jpg", true, "Pepperoni Pizza", 13.49m, 90, "Classic" },
                    { 7, 2, "Fresh vegetables with Mediterranean flavors", "/images/products/pizza3.jpg", true, "Vegetarian Supreme", 12.49m, 65, "Vegetarian" },
                    { 8, 2, "BBQ chicken with jalapeños and onions", "/images/products/pizza4.jpg", true, "Spicy BBQ Chicken Pizza", 14.99m, 75, "Spicy" },
                    { 9, 3, "Triple-decker with turkey, bacon, and vegetables", "/images/products/sandwich1.jpg", true, "Classic Club Sandwich", 7.99m, 85, "Classic" },
                    { 10, 3, "Grilled chicken with fresh veggies in a tortilla", "/images/products/sandwich2.jpg", true, "Grilled Chicken Wrap", 6.99m, 95, "Healthy" },
                    { 11, 3, "Tuna salad with melted cheese on toasted bread", "/images/products/sandwich3.jpg", true, "Tuna Melt", 7.49m, 70, "Classic" },
                    { 12, 4, "Classic Coca-Cola (500ml)", "/images/products/coke.jpg", true, "Coca-Cola", 1.99m, 200, "Classic" },
                    { 13, 4, "Freshly squeezed orange juice", "/images/products/orange_juice.jpg", true, "Fresh Orange Juice", 3.49m, 120, "Healthy" },
                    { 14, 4, "Cold brew coffee with ice", "/images/products/iced_coffee.jpg", true, "Iced Coffee", 3.99m, 110, "Premium" },
                    { 15, 4, "Fresh strawberry blended smoothie", "/images/products/smoothie.jpg", true, "Strawberry Smoothie", 4.49m, 90, "Healthy" },
                    { 16, 5, "Warm chocolate brownie with vanilla ice cream", "/images/products/brownie.jpg", true, "Chocolate Brownie", 4.99m, 80, "Classic" },
                    { 17, 5, "Classic apple pie with cinnamon", "/images/products/apple_pie.jpg", true, "Apple Pie", 3.99m, 75, "Classic" },
                    { 18, 5, "Premium vanilla ice cream (3 scoops)", "/images/products/ice_cream.jpg", true, "Vanilla Ice Cream", 3.49m, 100, "Classic" },
                    { 19, 6, "Crispy golden fries", "/images/products/fries.jpg", true, "French Fries", 2.99m, 150, "Classic" },
                    { 20, 6, "Crispy chicken nuggets with dipping sauce", "/images/products/nuggets.jpg", true, "Chicken Nuggets (6pc)", 4.99m, 130, "Classic" },
                    { 21, 6, "Crispy battered onion rings", "/images/products/onion_rings.jpg", true, "Onion Rings", 3.49m, 100, "Classic" },
                    { 22, 7, "Eggs, sausage, cheese, and salsa in a tortilla", "/images/products/burrito.jpg", true, "Breakfast Burrito", 6.49m, 70, "Classic" },
                    { 23, 7, "Fluffy pancakes with syrup and butter", "/images/products/pancakes.jpg", true, "Pancake Stack", 5.99m, 85, "Classic" },
                    { 24, 7, "Oats, fruits, nuts, and honey", "/images/products/breakfast_bowl.jpg", true, "Healthy Breakfast Bowl", 7.49m, 60, "Healthy" }
                });

            migrationBuilder.InsertData(
                table: "ComboProducts",
                columns: new[] { "ComboId", "ProductId", "Quantity" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 1, 12, 1 },
                    { 1, 19, 1 },
                    { 2, 6, 1 },
                    { 2, 12, 2 },
                    { 2, 16, 1 },
                    { 3, 1, 2 },
                    { 3, 5, 2 },
                    { 3, 12, 4 },
                    { 3, 19, 2 },
                    { 4, 14, 1 },
                    { 4, 22, 1 },
                    { 4, 23, 1 },
                    { 5, 3, 1 },
                    { 5, 10, 1 },
                    { 5, 15, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_User_Email_Unique",
                table: "AspNetUsers",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Category_Name_Unique",
                table: "Categories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ComboProducts_ProductId",
                table: "ComboProducts",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Order_OrderDate",
                table: "Orders",
                column: "OrderDate");

            migrationBuilder.CreateIndex(
                name: "IX_Order_Status",
                table: "Orders",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_Name",
                table: "Products",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Product_Price",
                table: "Products",
                column: "Price");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "ComboProducts");

            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Combos");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}

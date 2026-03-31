using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ASM_FOOD.Migrations
{
    /// <inheritdoc />
    public partial class updateProductName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1,
                columns: new[] { "Description", "ImageUrl", "Name" },
                values: new object[] { "Thịt tươi sống, đông lạnh chất lượng cao", "./images/Artboard_1_copy_19_180x.png", "Thịt" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2,
                columns: new[] { "Description", "ImageUrl", "Name" },
                values: new object[] { "Gia vị, nước sốt, nước chấm", "./images/Artboard_1_copy_20_180x.png", "Gia vị" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3,
                columns: new[] { "Description", "ImageUrl", "Name" },
                values: new object[] { "Cá tươi, hải sản đa dạng", "./images/Artboard_1_copy_21_180x.avif", "Cá - Hải sản" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4,
                columns: new[] { "Description", "ImageUrl", "Name" },
                values: new object[] { "Nước giải khát, nước ép, sữa các loại", "./images/Artboard_1_copy_22_180x.avif", "Đồ uống" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5,
                columns: new[] { "Description", "ImageUrl", "Name" },
                values: new object[] { "Snack, kẹo, bánh ngọt đa dạng", "./images/Artboard_1_copy_23_180x.avif", "Bánh kẹo" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6,
                columns: new[] { "Description", "ImageUrl", "Name" },
                values: new object[] { "Thực phẩm khô, bột, ngũ cốc", "./images/Artboard_1_copy_24_180x.avif", "Đồ khô" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7,
                columns: new[] { "Description", "ImageUrl", "Name" },
                values: new object[] { "Rau củ quả tươi mỗi ngày", "./images/Artboard_1_copy_25_180x.avif", "Rau - Củ" });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 1,
                columns: new[] { "Description", "DiscountPrice", "ImageUrl", "Name", "ValidFrom", "ValidTo" },
                values: new object[] { "Thịt bò + Hải sản + Rau củ + Nước mắm", 350000m, "~/images/product-combo-1", "Combo Nấu Lẩu", new DateTime(2026, 1, 19, 18, 24, 29, 496, DateTimeKind.Local).AddTicks(9054), new DateTime(2026, 4, 19, 18, 24, 29, 499, DateTimeKind.Local).AddTicks(5906) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 2,
                columns: new[] { "Description", "DiscountPrice", "ImageUrl", "Name", "ValidFrom", "ValidTo" },
                values: new object[] { "2kg Thịt hỗn hợp + Hải sản + Đồ uống + Gia vị", 580000m, "~/images/product-combo-2", "Combo Tiệc Gia Đình", new DateTime(2026, 1, 19, 18, 24, 29, 499, DateTimeKind.Local).AddTicks(7374), new DateTime(2026, 3, 20, 18, 24, 29, 499, DateTimeKind.Local).AddTicks(7380) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 3,
                columns: new[] { "Description", "DiscountPrice", "ImageUrl", "Name", "ValidFrom", "ValidTo" },
                values: new object[] { "Gạo 5kg + Thịt + Rau củ + Gia vị + Đồ khô", 450000m, "~/images/product-combo-3", "Combo Tuần Tiết Kiệm", new DateTime(2026, 1, 19, 18, 24, 29, 499, DateTimeKind.Local).AddTicks(7394), new DateTime(2026, 5, 19, 18, 24, 29, 499, DateTimeKind.Local).AddTicks(7395) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 4,
                columns: new[] { "Description", "DiscountPrice", "ImageUrl", "Name", "ValidFrom", "ValidTo" },
                values: new object[] { "Rau củ + Trứng + Sữa tươi + Bánh mì", 95000m, "~/images/product-combo-4", "Combo Bữa Sáng Healthy", new DateTime(2026, 1, 19, 18, 24, 29, 499, DateTimeKind.Local).AddTicks(7398), new DateTime(2026, 2, 18, 18, 24, 29, 499, DateTimeKind.Local).AddTicks(7399) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 5,
                columns: new[] { "Description", "DiscountPrice", "ImageUrl", "Name", "ValidFrom", "ValidTo" },
                values: new object[] { "Thịt bò + Thịt heo + Hải sản + Rau nướng + Gia vị", 520000m, "~/images/product-combo-5", "Combo BBQ Cuối Tuần", new DateTime(2026, 1, 19, 18, 24, 29, 499, DateTimeKind.Local).AddTicks(7402), new DateTime(2026, 4, 19, 18, 24, 29, 499, DateTimeKind.Local).AddTicks(7403) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Theme" },
                values: new object[] { "Thịt bò Úc nhập khẩu, thượng hạng (500g)", "~/product-meat-1", "Thịt bò Úc", 150000m, "Premium" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Thịt heo ba chỉ tươi ngon (500g)", "~/images/product-meat-2", "Thịt heo ba chỉ", 65000m, 120, "Phổ biến" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Thịt gà ta sạch, không hóa chất (1kg)", "~/images/product-meat-3", "Thịt gà ta", 90000m, 80, "Sạch" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock" },
                values: new object[] { "Thăn bò Kobe cao cấp (300g)", "~/images/product-meat-4", "Thăn bò Kobe", 280000m, 30 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Nước mắm truyền thống 30 độ đạm (500ml)", "~/images/product-spices-1", "Nước mắm Nam Ngư", 35000m, 200, "Truyền thống" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Tương ớt cay nồng, đậm đà (270g)", "~/images/product-spices-2", "Tương ớt Chin-su", 18000m, 180, "Cay" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Dầu ăn cao cấp từ đậu nành (1L)", "~/images/product-spices-3", "Dầu ăn Simply", 45000m, 150, "Hàng ngày" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Bột canh điểm vị đậm đà (400g)", "~/images/product-spices-4", "Bột canh Ajinomoto", 25000m, 160, "Phổ biến" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Cá hồi nhập khẩu Na Uy (500g)", "~/images/product-seafood-1", "Cá hồi Na Uy", 180000m, 60, "Premium" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Tôm sú biển tươi sống (500g)", "~/images/product-seafood-2", "Tôm sú tươi", 250000m, 45, "Tươi sống" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Theme" },
                values: new object[] { "Mực ống tươi ngon (500g)", "~/images/product-seafood-3", "Mực ống tươi", 95000m, "Biển" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12,
                columns: new[] { "Description", "ImageUrl", "Price", "Stock", "Theme" },
                values: new object[] { "Nước ngọt Coca-Cola (330ml)", "~/images/product-drink-1", 10000m, 300, "Phổ biến" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Nước cam ép tươi (1L)", "~/images/product-drink-2", "Nước cam Minute Maid", 28000m, 150, "Trái cây" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Sữa tươi tiệt trùng không đường (1L)", "~/images/product-drink-3", "Sữa tươi TH True Milk", 32000m, 120, "Sức khỏe" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Trà xanh không độ (500ml)", "~/images/product-drink-4", "Trà xanh C2", 8000m, 200, "Giải khát" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Bánh quy Oreo kem vani (137g)", "~/images/product-snack-1", "Bánh Oreo", 18000m, 180, "Bánh quy" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 17,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Snack khoai tây vị tự nhiên (60g)", "~/images/product-snack-2", "Snack Oishi", 8000m, 220, "Snack" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 18,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Kẹo sữa hương vị hỗn hợp (120g)", "~/images/product-snack-3", "Kẹo Alpenliebe", 15000m, 160, "Kẹo" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 19,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Gạo ST25 Sóc Trăng cao cấp (5kg)", "~/images/product-dryfood-1", "Gạo ST25", 120000m, 90, "Premium" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 20,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Mì tôm chua cay (30 gói)", "~/images/product-dryfood-2", "Mì Hảo Hảo", 85000m, 140, "Tiện lợi" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 21,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Bột mì đa dụng (1kg)", "~/images/product-dryfood-3", "Bột mì Meizan", 22000m, 130, "Làm bánh" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 22,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Cải thảo tươi sạch (500g)", "~/images/product-vegetable-1", "Cải thảo", 12000m, 100, "Sạch" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 23,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Cà rốt Đà Lạt giòn ngọt (500g)", "~/images/product-vegetable-2", "Cà rốt Đà Lạt", 18000m, 120, "Đà Lạt" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 24,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Rau muống tươi sạch (500g)", "~/images/product-vegetable-3", "Rau muống", 8000m, 150, "Phổ biến" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1,
                columns: new[] { "Description", "ImageUrl", "Name" },
                values: new object[] { "Delicious burgers with premium ingredients", "/images/categories/burgers.jpg", "Burgers" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2,
                columns: new[] { "Description", "ImageUrl", "Name" },
                values: new object[] { "Hot and fresh pizzas with various toppings", "/images/categories/pizza.jpg", "Pizza" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3,
                columns: new[] { "Description", "ImageUrl", "Name" },
                values: new object[] { "Fresh sandwiches and wraps", "/images/categories/sandwiches.jpg", "Sandwiches" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4,
                columns: new[] { "Description", "ImageUrl", "Name" },
                values: new object[] { "Refreshing drinks and smoothies", "/images/categories/beverages.jpg", "Beverages" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5,
                columns: new[] { "Description", "ImageUrl", "Name" },
                values: new object[] { "Sweet treats and ice cream", "/images/categories/desserts.jpg", "Desserts" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6,
                columns: new[] { "Description", "ImageUrl", "Name" },
                values: new object[] { "Fries, nuggets, and side dishes", "/images/categories/sides.jpg", "Sides" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7,
                columns: new[] { "Description", "ImageUrl", "Name" },
                values: new object[] { "Morning specials and breakfast items", "/images/categories/breakfast.jpg", "Breakfast" });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 1,
                columns: new[] { "Description", "DiscountPrice", "ImageUrl", "Name", "ValidFrom", "ValidTo" },
                values: new object[] { "Classic Burger + Fries + Drink", 11.99m, "/images/combos/combo1.jpg", "Classic Burger Meal", new DateTime(2026, 1, 18, 17, 35, 18, 411, DateTimeKind.Local).AddTicks(9650), new DateTime(2026, 4, 18, 17, 35, 18, 413, DateTimeKind.Local).AddTicks(4651) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 2,
                columns: new[] { "Description", "DiscountPrice", "ImageUrl", "Name", "ValidFrom", "ValidTo" },
                values: new object[] { "Large Pizza + 2 Beverages + Dessert", 19.99m, "/images/combos/combo2.jpg", "Pizza Party Deal", new DateTime(2026, 1, 18, 17, 35, 18, 413, DateTimeKind.Local).AddTicks(5712), new DateTime(2026, 3, 19, 17, 35, 18, 413, DateTimeKind.Local).AddTicks(5716) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 3,
                columns: new[] { "Description", "DiscountPrice", "ImageUrl", "Name", "ValidFrom", "ValidTo" },
                values: new object[] { "2 Burgers + 2 Pizzas + 4 Drinks + 2 Sides", 39.99m, "/images/combos/combo3.jpg", "Family Feast", new DateTime(2026, 1, 18, 17, 35, 18, 413, DateTimeKind.Local).AddTicks(5723), new DateTime(2026, 5, 18, 17, 35, 18, 413, DateTimeKind.Local).AddTicks(5723) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 4,
                columns: new[] { "Description", "DiscountPrice", "ImageUrl", "Name", "ValidFrom", "ValidTo" },
                values: new object[] { "Breakfast Burrito + Pancakes + Coffee", 14.99m, "/images/combos/combo4.jpg", "Breakfast Special", new DateTime(2026, 1, 18, 17, 35, 18, 413, DateTimeKind.Local).AddTicks(5725), new DateTime(2026, 2, 17, 17, 35, 18, 413, DateTimeKind.Local).AddTicks(5726) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 5,
                columns: new[] { "Description", "DiscountPrice", "ImageUrl", "Name", "ValidFrom", "ValidTo" },
                values: new object[] { "Veggie Burger + Salad + Smoothie", 13.49m, "/images/combos/combo5.jpg", "Healthy Choice Combo", new DateTime(2026, 1, 18, 17, 35, 18, 413, DateTimeKind.Local).AddTicks(5728), new DateTime(2026, 4, 18, 17, 35, 18, 413, DateTimeKind.Local).AddTicks(5728) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Theme" },
                values: new object[] { "Juicy beef patty with lettuce, tomato, and special sauce", "/images/products/burger1.jpg", "Classic Beef Burger", 8.99m, "Classic" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Crispy chicken with spicy mayo and jalapeños", "/images/products/burger2.jpg", "Spicy Chicken Burger", 9.49m, 80, "Spicy" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Plant-based patty with fresh vegetables", "/images/products/burger3.jpg", "Veggie Deluxe Burger", 8.49m, 60, "Vegetarian" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock" },
                values: new object[] { "Premium angus beef with caramelized onions and cheese", "/images/products/burger4.jpg", "Premium Angus Burger", 12.99m, 50 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Classic tomato sauce, mozzarella, and basil", "/images/products/pizza1.jpg", "Margherita Pizza", 11.99m, 70, "Classic" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Loaded with pepperoni and extra cheese", "/images/products/pizza2.jpg", "Pepperoni Pizza", 13.49m, 90, "Classic" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Fresh vegetables with Mediterranean flavors", "/images/products/pizza3.jpg", "Vegetarian Supreme", 12.49m, 65, "Vegetarian" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "BBQ chicken with jalapeños and onions", "/images/products/pizza4.jpg", "Spicy BBQ Chicken Pizza", 14.99m, 75, "Spicy" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Triple-decker with turkey, bacon, and vegetables", "/images/products/sandwich1.jpg", "Classic Club Sandwich", 7.99m, 85, "Classic" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Grilled chicken with fresh veggies in a tortilla", "/images/products/sandwich2.jpg", "Grilled Chicken Wrap", 6.99m, 95, "Healthy" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Theme" },
                values: new object[] { "Tuna salad with melted cheese on toasted bread", "/images/products/sandwich3.jpg", "Tuna Melt", 7.49m, "Classic" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12,
                columns: new[] { "Description", "ImageUrl", "Price", "Stock", "Theme" },
                values: new object[] { "Classic Coca-Cola (500ml)", "/images/products/coke.jpg", 1.99m, 200, "Classic" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Freshly squeezed orange juice", "/images/products/orange_juice.jpg", "Fresh Orange Juice", 3.49m, 120, "Healthy" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Cold brew coffee with ice", "/images/products/iced_coffee.jpg", "Iced Coffee", 3.99m, 110, "Premium" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Fresh strawberry blended smoothie", "/images/products/smoothie.jpg", "Strawberry Smoothie", 4.49m, 90, "Healthy" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Warm chocolate brownie with vanilla ice cream", "/images/products/brownie.jpg", "Chocolate Brownie", 4.99m, 80, "Classic" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 17,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Classic apple pie with cinnamon", "/images/products/apple_pie.jpg", "Apple Pie", 3.99m, 75, "Classic" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 18,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Premium vanilla ice cream (3 scoops)", "/images/products/ice_cream.jpg", "Vanilla Ice Cream", 3.49m, 100, "Classic" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 19,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Crispy golden fries", "/images/products/fries.jpg", "French Fries", 2.99m, 150, "Classic" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 20,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Crispy chicken nuggets with dipping sauce", "/images/products/nuggets.jpg", "Chicken Nuggets (6pc)", 4.99m, 130, "Classic" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 21,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Crispy battered onion rings", "/images/products/onion_rings.jpg", "Onion Rings", 3.49m, 100, "Classic" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 22,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Eggs, sausage, cheese, and salsa in a tortilla", "/images/products/burrito.jpg", "Breakfast Burrito", 6.49m, 70, "Classic" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 23,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Fluffy pancakes with syrup and butter", "/images/products/pancakes.jpg", "Pancake Stack", 5.99m, 85, "Classic" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 24,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Stock", "Theme" },
                values: new object[] { "Oats, fruits, nuts, and honey", "/images/products/breakfast_bowl.jpg", "Healthy Breakfast Bowl", 7.49m, 60, "Healthy" });
        }
    }
}

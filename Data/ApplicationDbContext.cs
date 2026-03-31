using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ASM_FOOD.Models.Entities;

namespace ASM_FOOD.Data
{
    /// <summary>
    /// ApplicationDbContext with EF Core configurations
    /// Implements Code First approach with Fluent API and Data Seeding
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Suppress the PendingModelChangesWarning
            optionsBuilder.ConfigureWarnings(warnings =>
                warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
        }

        // DbSets for all entities
        public required DbSet<Category> Categories { get; set; }
        public required DbSet<Product> Products { get; set; }
        public required DbSet<Combo> Combos { get; set; }
        public required DbSet<ComboProduct> ComboProducts { get; set; }
        public required DbSet<Order> Orders { get; set; }
        public required DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ==================== FLUENT API CONFIGURATIONS ====================

            // ComboProduct: Composite Primary Key
            modelBuilder.Entity<ComboProduct>()
                .HasKey(cp => new { cp.ComboId, cp.ProductId });

            modelBuilder.Entity<ComboProduct>()
                .HasOne(cp => cp.Combo)
                .WithMany(c => c.ComboProducts)
                .HasForeignKey(cp => cp.ComboId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ComboProduct>()
                .HasOne(cp => cp.Product)
                .WithMany(p => p.ComboProducts)
                .HasForeignKey(cp => cp.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Product: Decimal precision and indexes
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Name)
                .HasDatabaseName("IX_Product_Name");

            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Price)
                .HasDatabaseName("IX_Product_Price");

            modelBuilder.Entity<Product>()
                .HasIndex(p => p.CategoryId)
                .HasDatabaseName("IX_Product_CategoryId");

            // Category: Unique constraint and index
            modelBuilder.Entity<Category>()
                .HasIndex(c => c.Name)
                .IsUnique()
                .HasDatabaseName("IX_Category_Name_Unique");

            // Combo: Decimal precision
            modelBuilder.Entity<Combo>()
                .Property(c => c.DiscountPrice)
                .HasPrecision(18, 2);

            // Order: Decimal precision and indexes
            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .HasIndex(o => o.OrderDate)
                .HasDatabaseName("IX_Order_OrderDate");

            modelBuilder.Entity<Order>()
                .HasIndex(o => o.Status)
                .HasDatabaseName("IX_Order_Status");

            // Order: Cascade delete for OrderDetails
            modelBuilder.Entity<Order>()
                .HasMany(o => o.OrderDetails)
                .WithOne(od => od.Order)
                .OnDelete(DeleteBehavior.Cascade);

            // OrderDetail: Decimal precision
            modelBuilder.Entity<OrderDetail>()
                .Property(od => od.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderDetail>()
                .Property(od => od.SubTotal)
                .HasPrecision(18, 2);

            // User: Additional indexes for performance
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique()
                .HasDatabaseName("IX_User_Email_Unique");

            // ==================== DATA SEEDING ====================
            SeedData(modelBuilder);
        }

        /// <summary>
        /// Seeds initial data for the database
        /// </summary>
        private void SeedData(ModelBuilder modelBuilder)
        {
            // Note: Identity roles and users will be seeded separately in SeedData.cs
            // to handle password hashing properly

            // Seed Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, Name = "Thịt", Description = "Thịt tươi sống, đông lạnh chất lượng cao", ImageUrl = "~/images/Artboard_1_copy_19_180x.jpg", IsActive = true },
                new Category { CategoryId = 2, Name = "Gia vị", Description = "Gia vị, nước sốt, nước chấm", ImageUrl = "~/images/Artboard_1_copy_20_180x.jpg", IsActive = true },
                new Category { CategoryId = 3, Name = "Cá - Hải sản", Description = "Cá tươi, hải sản đa dạng", ImageUrl = "~/images/Artboard_1_copy_21_180x.jpg", IsActive = true },
                new Category { CategoryId = 4, Name = "Đồ uống", Description = "Nước giải khát, nước ép, sữa các loại", ImageUrl = "~/images/Artboard_1_copy_22_180x.jpg", IsActive = true },
                new Category { CategoryId = 5, Name = "Bánh kẹo", Description = "Snack, kẹo, bánh ngọt đa dạng", ImageUrl = "~/images/Artboard_1_copy_23_180x.jpg", IsActive = true },
                new Category { CategoryId = 6, Name = "Đồ khô", Description = "Thực phẩm khô, bột, ngũ cốc", ImageUrl = "~/images/Artboard_1_copy_24_180x.jpg", IsActive = true },
                new Category { CategoryId = 7, Name = "Rau - Củ", Description = "Rau củ quả tươi mỗi ngày", ImageUrl = "~/images/Artboard_1_copy_19_180x.jpg", IsActive = true }
            );

            // Seed Products - Grocery Items
            modelBuilder.Entity<Product>().HasData(
                // Thịt (Meat) - Category 1
                new Product { ProductId = 1, Name = "Thịt bò Úc", Description = "Thịt bò Úc nhập khẩu, thượng hạng (500g)", Price = 150000m, CategoryId = 1, Stock = 100, Theme = "Premium", ImageUrl = "~/images/product-meat-1.jpg", IsActive = true },
                new Product { ProductId = 2, Name = "Thịt heo ba chỉ", Description = "Thịt heo ba chỉ tươi ngon (500g)", Price = 65000m, CategoryId = 1, Stock = 120, Theme = "Phổ biến", ImageUrl = "~/images/product-meat-2.jpg", IsActive = true },
                new Product { ProductId = 3, Name = "Thịt gà ta", Description = "Thịt gà ta sạch, không hóa chất (1kg)", Price = 90000m, CategoryId = 1, Stock = 80, Theme = "Sạch", ImageUrl = "~/images/product-meat-3.jpg", IsActive = true },
                new Product { ProductId = 4, Name = "Thăn bò Kobe", Description = "Thăn bò Kobe cao cấp (300g)", Price = 280000m, CategoryId = 1, Stock = 30, Theme = "Premium", ImageUrl = "~/images/product-meat-4.jpg", IsActive = true },
                
                // Gia vị (Spices/Condiments) - Category 2
                new Product { ProductId = 5, Name = "Nước mắm Nam Ngư", Description = "Nước mắm truyền thống 30 độ đạm (500ml)", Price = 35000m, CategoryId = 2, Stock = 200, Theme = "Truyền thống", ImageUrl = "~/images/product-spice-1.jpg", IsActive = true },
                new Product { ProductId = 6, Name = "Tương ớt Chin-su", Description = "Tương ớt cay nồng, đậm đà (270g)", Price = 18000m, CategoryId = 2, Stock = 180, Theme = "Cay", ImageUrl = "~/images/product-spice-2.jpg", IsActive = true },
                new Product { ProductId = 7, Name = "Dầu ăn Simply", Description = "Dầu ăn cao cấp từ đậu nành (1L)", Price = 45000m, CategoryId = 2, Stock = 150, Theme = "Hàng ngày", ImageUrl = "~/images/product-spice-3.jpg", IsActive = true },
                new Product { ProductId = 8, Name = "Bột canh Ajinomoto", Description = "Bột canh điểm vị đậm đà (400g)", Price = 25000m, CategoryId = 2, Stock = 160, Theme = "Phổ biến", ImageUrl = "~/images/product-spice-4.jpg", IsActive = true },
                
                // Cá - Hải sản (Seafood) - Category 3
                new Product { ProductId = 9, Name = "Cá hồi Na Uy", Description = "Cá hồi nhập khẩu Na Uy (500g)", Price = 180000m, CategoryId = 3, Stock = 60, Theme = "Premium", ImageUrl = "~/images/product-fish-1.jpg", IsActive = true },
                new Product { ProductId = 10, Name = "Tôm sú tươi", Description = "Tôm sú biển tươi sống (500g)", Price = 250000m, CategoryId = 3, Stock = 45, Theme = "Tươi sống", ImageUrl = "~/images/product-fish-2.jpg", IsActive = true },
                new Product { ProductId = 11, Name = "Mực ống tươi", Description = "Mực ống tươi ngon (500g)", Price = 95000m, CategoryId = 3, Stock = 70, Theme = "Biển", ImageUrl = "~/images/product-fish-3.jpg", IsActive = true },
                
                // Đồ uống (Beverages) - Category 4
                new Product { ProductId = 12, Name = "Coca-Cola", Description = "Nước ngọt Coca-Cola (330ml)", Price = 10000m, CategoryId = 4, Stock = 300, Theme = "Phổ biến", ImageUrl = "~/images/product-drink-1.jpg", IsActive = true },
                new Product { ProductId = 13, Name = "Nước cam Minute Maid", Description = "Nước cam ép tươi (1L)", Price = 28000m, CategoryId = 4, Stock = 150, Theme = "Trái cây", ImageUrl = "~/images/product-drink-2.jpg", IsActive = true },
                new Product { ProductId = 14, Name = "Sữa tươi TH True Milk", Description = "Sữa tươi tiệt trùng không đường (1L)", Price = 32000m, CategoryId = 4, Stock = 120, Theme = "Sức khỏe", ImageUrl = "~/images/product-drink-3.jpg", IsActive = true },
                new Product { ProductId = 15, Name = "Trà xanh C2", Description = "Trà xanh không độ (500ml)", Price = 8000m, CategoryId = 4, Stock = 200, Theme = "Giải khát", ImageUrl = "~/images/product-drink-4.jpg", IsActive = true },
                
                // Bánh kẹo (Snacks) - Category 5
                new Product { ProductId = 16, Name = "Bánh Oreo", Description = "Bánh quy Oreo kem vani (137g)", Price = 18000m, CategoryId = 5, Stock = 180, Theme = "Bánh quy", ImageUrl = "~/images/product-snack-1.jpg", IsActive = true },
                new Product { ProductId = 17, Name = "Snack Oishi", Description = "Snack khoai tây vị tự nhiên (60g)", Price = 8000m, CategoryId = 5, Stock = 220, Theme = "Snack", ImageUrl = "~/images/product-snack-2.jpg", IsActive = true },
                new Product { ProductId = 18, Name = "Kẹo Alpenliebe", Description = "Kẹo sữa hương vị hỗn hợp (120g)", Price = 15000m, CategoryId = 5, Stock = 160, Theme = "Kẹo", ImageUrl = "~/images/product-snack-3.jpg", IsActive = true },
                
                // Đồ khô (Dry goods) - Category 6
                new Product { ProductId = 19, Name = "Gạo ST25", Description = "Gạo ST25 Sóc Trăng cao cấp (5kg)", Price = 120000m, CategoryId = 6, Stock = 90, Theme = "Premium", ImageUrl = "~/images/product-dryfood-1.jpg", IsActive = true },
                new Product { ProductId = 20, Name = "Mì Hảo Hảo", Description = "Mì tôm chua cay (30 gói)", Price = 85000m, CategoryId = 6, Stock = 140, Theme = "Tiện lợi", ImageUrl = "~/images/product-dryfood-2.jpg", IsActive = true },
                new Product { ProductId = 21, Name = "Bột mì Meizan", Description = "Bột mì đa dụng (1kg)", Price = 22000m, CategoryId = 6, Stock = 130, Theme = "Làm bánh", ImageUrl = "~/images/product-dryfood-3.jpg", IsActive = true },
                
                // Rau - Củ (Vegetables) - Category 7
                new Product { ProductId = 22, Name = "Cải thảo", Description = "Cải thảo tươi sạch (500g)", Price = 12000m, CategoryId = 7, Stock = 100, Theme = "Sạch", ImageUrl = "~/images/product-vegetable-1.jpg", IsActive = true },
                new Product { ProductId = 23, Name = "Cà rốt Đà Lạt", Description = "Cà rốt Đà Lạt giòn ngọt (500g)", Price = 18000m, CategoryId = 7, Stock = 120, Theme = "Đà Lạt", ImageUrl = "~/images/product-vegetable-2.jpg", IsActive = true },
                new Product { ProductId = 24, Name = "Rau muống", Description = "Rau muống tươi sạch (500g)", Price = 8000m, CategoryId = 7, Stock = 150, Theme = "Phổ biến", ImageUrl = "~/images/product-vegetable-3.jpg", IsActive = true }
            );

            // Seed Combos - Grocery Packages
            modelBuilder.Entity<Combo>().HasData(
                new Combo 
                { 
                    ComboId = 1, 
                    Name = "Combo Nấu Lẩu", 
                    Description = "Thịt bò + Hải sản + Rau củ + Nước mắm", 
                    DiscountPrice = 350000m, 
                    ValidFrom = DateTime.Now, 
                    ValidTo = DateTime.Now.AddDays(90), 
                    ImageUrl = "~/images/product-combo-1.jpg", 
                    IsActive = true 
                },
                new Combo 
                { 
                    ComboId = 2, 
                    Name = "Combo Tiệc Gia Đình", 
                    Description = "2kg Thịt hỗn hợp + Hải sản + Đồ uống + Gia vị", 
                    DiscountPrice = 580000m, 
                    ValidFrom = DateTime.Now, 
                    ValidTo = DateTime.Now.AddDays(60), 
                    ImageUrl = "~/images/product-combo-2.jpg", 
                    IsActive = true 
                },
                new Combo 
                { 
                    ComboId = 3, 
                    Name = "Combo Tuần Tiết Kiệm", 
                    Description = "Gạo 5kg + Thịt + Rau củ + Gia vị + Đồ khô", 
                    DiscountPrice = 450000m, 
                    ValidFrom = DateTime.Now, 
                    ValidTo = DateTime.Now.AddDays(120), 
                    ImageUrl = "~/images/product-combo-3.jpg", 
                    IsActive = true 
                },
                new Combo 
                { 
                    ComboId = 4, 
                    Name = "Combo Bữa Sáng Healthy", 
                    Description = "Rau củ + Trứng + Sữa tươi + Bánh mì", 
                    DiscountPrice = 95000m, 
                    ValidFrom = DateTime.Now, 
                    ValidTo = DateTime.Now.AddDays(30), 
                    ImageUrl = "~/images/product-combo-4.jpg", 
                    IsActive = true 
                },
                new Combo 
                { 
                    ComboId = 5, 
                    Name = "Combo BBQ Cuối Tuần", 
                    Description = "Thịt bò + Thịt heo + Hải sản + Rau nướng + Gia vị", 
                    DiscountPrice = 520000m, 
                    ValidFrom = DateTime.Now, 
                    ValidTo = DateTime.Now.AddDays(90), 
                    ImageUrl = "~/images/product-combo-5.jpg", 
                    IsActive = true 
                }
            );

            // Seed ComboProducts (junction table data)
            modelBuilder.Entity<ComboProduct>().HasData(
                // Combo 1: Classic Burger Meal
                new ComboProduct { ComboId = 1, ProductId = 1, Quantity = 1 }, // Classic Burger
                new ComboProduct { ComboId = 1, ProductId = 19, Quantity = 1 }, // Fries
                new ComboProduct { ComboId = 1, ProductId = 12, Quantity = 1 }, // Coke
                
                // Combo 2: Pizza Party Deal
                new ComboProduct { ComboId = 2, ProductId = 6, Quantity = 1 }, // Pepperoni Pizza
                new ComboProduct { ComboId = 2, ProductId = 12, Quantity = 2 }, // 2x Coke
                new ComboProduct { ComboId = 2, ProductId = 16, Quantity = 1 }, // Brownie
                
                // Combo 3: Family Feast
                new ComboProduct { ComboId = 3, ProductId = 1, Quantity = 2 }, // 2x Burgers
                new ComboProduct { ComboId = 3, ProductId = 5, Quantity = 2 }, // 2x Pizza
                new ComboProduct { ComboId = 3, ProductId = 12, Quantity = 4 }, // 4x Drink
                new ComboProduct { ComboId = 3, ProductId = 19, Quantity = 2 }, // 2x Fries
                
                // Combo 4: Breakfast Special
                new ComboProduct { ComboId = 4, ProductId = 22, Quantity = 1 }, // Breakfast Burrito
                new ComboProduct { ComboId = 4, ProductId = 23, Quantity = 1 }, // Pancakes
                new ComboProduct { ComboId = 4, ProductId = 14, Quantity = 1 }, // Iced Coffee
                
                // Combo 5: Healthy Choice
                new ComboProduct { ComboId = 5, ProductId = 3, Quantity = 1 }, // Veggie Burger
                new ComboProduct { ComboId = 5, ProductId = 10, Quantity = 1 }, // Grilled Chicken Wrap
                new ComboProduct { ComboId = 5, ProductId = 15, Quantity = 1 }  // Smoothie
            );
        }
    }
}

using Microsoft.AspNetCore.Identity;
using ASM_FOOD.Models.Entities;

namespace ASM_FOOD.Data
{
    /// <summary>
    /// Seeds initial Identity roles and users
    /// Must be called during application startup after database creation
    /// </summary>
    public static class SeedIdentityData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<User>>();

            // Seed Roles
            string[] roleNames = { "Admin", "Customer" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Seed Admin User
            var adminEmail = "admin@sunsmartfood.vn";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            
            if (adminUser == null)
            {
                adminUser = new User
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FullName = "System Administrator",
                    Phone = "+1234567890",
                    Address = "123 Admin Street, Fast Food City",
                    DateOfBirth = new DateTime(1990, 1, 1),
                    CreatedAt = DateTime.Now
                };

                var result = await userManager.CreateAsync(adminUser, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Seed Sample Customer
            var customerEmail = "customer@example.com";
            var customerUser = await userManager.FindByEmailAsync(customerEmail);
            
            if (customerUser == null)
            {
                customerUser = new User
                {
                    UserName = customerEmail,
                    Email = customerEmail,
                    EmailConfirmed = true,
                    FullName = "John Doe",
                    Phone = "+1987654321",
                    Address = "456 Customer Avenue, Food Town",
                    DateOfBirth = new DateTime(1995, 5, 15),
                    CreatedAt = DateTime.Now
                };

                var result = await userManager.CreateAsync(customerUser, "Customer@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(customerUser, "Customer");

                    // Create sample orders for this customer
                    await SeedSampleOrders(serviceProvider, customerUser.Id);
                }
            }
        }

        /// <summary>
        /// Seeds sample orders for demonstration
        /// </summary>
        private static async Task SeedSampleOrders(IServiceProvider serviceProvider, string userId)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // Check if orders already exist
            if (context.Orders.Any(o => o.UserId == userId))
                return;

            var orders = new List<Order>
            {
                new Order
                {
                    UserId = userId,
                    OrderDate = DateTime.Now.AddDays(-7),
                    TotalAmount = 23.97m,
                    Status = OrderStatus.Delivered,
                    DeliveryAddress = "456 Customer Avenue, Food Town",
                    Notes = "Please ring the doorbell",
                    OrderDetails = new List<OrderDetail>
                    {
                        new OrderDetail { ProductId = 1, Quantity = 1, UnitPrice = 8.99m, SubTotal = 8.99m },
                        new OrderDetail { ProductId = 19, Quantity = 1, UnitPrice = 2.99m, SubTotal = 2.99m },
                        new OrderDetail { ProductId = 12, Quantity = 1, UnitPrice = 1.99m, SubTotal = 1.99m },
                        new OrderDetail { ProductId = 16, Quantity = 2, UnitPrice = 4.99m, SubTotal = 9.99m }
                    }
                },
                new Order
                {
                    UserId = userId,
                    OrderDate = DateTime.Now.AddDays(-3),
                    TotalAmount = 34.46m,
                    Status = OrderStatus.Delivered,
                    DeliveryAddress = "456 Customer Avenue, Food Town",
                    Notes = "Leave at door if not home",
                    OrderDetails = new List<OrderDetail>
                    {
                        new OrderDetail { ProductId = 6, Quantity = 1, UnitPrice = 13.49m, SubTotal = 13.49m },
                        new OrderDetail { ProductId = 20, Quantity = 2, UnitPrice = 4.99m, SubTotal = 9.98m },
                        new OrderDetail { ProductId = 13, Quantity = 2, UnitPrice = 3.49m, SubTotal = 6.98m },
                        new OrderDetail { ProductId = 17, Quantity = 1, UnitPrice = 3.99m, SubTotal = 3.99m }
                    }
                },
                new Order
                {
                    UserId = userId,
                    OrderDate = DateTime.Now.AddHours(-5),
                    TotalAmount = 42.45m,
                    Status = OrderStatus.InDelivery,
                    DeliveryAddress = "456 Customer Avenue, Food Town",
                    Notes = "Call when arriving",
                    OrderDetails = new List<OrderDetail>
                    {
                        new OrderDetail { ProductId = 4, Quantity = 1, UnitPrice = 12.99m, SubTotal = 12.99m },
                        new OrderDetail { ProductId = 8, Quantity = 1, UnitPrice = 14.99m, SubTotal = 14.99m },
                        new OrderDetail { ProductId = 19, Quantity = 2, UnitPrice = 2.99m, SubTotal = 5.98m },
                        new OrderDetail { ProductId = 12, Quantity = 2, UnitPrice = 1.99m, SubTotal = 3.98m },
                        new OrderDetail { ProductId = 18, Quantity = 1, UnitPrice = 3.49m, SubTotal = 3.49m }
                    }
                },
                new Order
                {
                    UserId = userId,
                    OrderDate = DateTime.Now.AddMinutes(-30),
                    TotalAmount = 27.97m,
                    Status = OrderStatus.Pending,
                    DeliveryAddress = "789 Work Office, Business District",
                    Notes = "Deliver to reception desk",
                    OrderDetails = new List<OrderDetail>
                    {
                        new OrderDetail { ProductId = 2, Quantity = 1, UnitPrice = 9.49m, SubTotal = 9.49m },
                        new OrderDetail { ProductId = 7, Quantity = 1, UnitPrice = 12.49m, SubTotal = 12.49m },
                        new OrderDetail { ProductId = 19, Quantity = 1, UnitPrice = 2.99m, SubTotal = 2.99m },
                        new OrderDetail { ProductId = 14, Quantity = 1, UnitPrice = 3.99m, SubTotal = 3.99m }
                    }
                }
            };

            context.Orders.AddRange(orders);
            await context.SaveChangesAsync();
        }
    }
}

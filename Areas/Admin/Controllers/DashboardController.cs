using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ASM_FOOD.Data;

namespace ASM_FOOD.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Dashboard
        public async Task<IActionResult> Index()
        {
            // Statistics
            ViewBag.TotalUsers = await _context.Users.CountAsync();
            ViewBag.TotalProducts = await _context.Products.CountAsync();
            ViewBag.TotalCombos = await _context.Combos.CountAsync();
            ViewBag.TotalOrders = await _context.Orders.CountAsync();
            
            // Revenue this month
            var firstDayOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            ViewBag.MonthlyRevenue = await _context.Orders
                .Where(o => o.OrderDate >= firstDayOfMonth && o.Status != Models.Entities.OrderStatus.Cancelled)
                .SumAsync(o => o.TotalAmount);

            // Recent orders (last 10)
            var recentOrders = await _context.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.OrderDate)
                .Take(10)
                .ToListAsync();
            ViewBag.RecentOrders = recentOrders;

            // Orders by status
            ViewBag.PendingCount = await _context.Orders.CountAsync(o => o.Status == Models.Entities.OrderStatus.Pending);
            ViewBag.ProcessingCount = await _context.Orders.CountAsync(o => o.Status == Models.Entities.OrderStatus.Processing);
            ViewBag.ShippedCount = await _context.Orders.CountAsync(o => o.Status == Models.Entities.OrderStatus.Shipped);
            ViewBag.DeliveredCount = await _context.Orders.CountAsync(o => o.Status == Models.Entities.OrderStatus.Delivered);

            return View();
        }
    }
}

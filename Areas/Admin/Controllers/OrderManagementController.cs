using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ASM_FOOD.Data;
using ASM_FOOD.Models.Entities;

namespace ASM_FOOD.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class OrderManagementController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderManagementController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/OrderManagement
        public async Task<IActionResult> Index(OrderStatus? status, int page = 1)
        {
            int pageSize = 20;
            var query = _context.Orders
                .Include(o => o.User)
                .AsQueryable();

            // Filter by status
            if (status.HasValue)
            {
                query = query.Where(o => o.Status == status.Value);
                ViewBag.SelectedStatus = status.Value;
            }

            var totalItems = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var orders = await query
                .OrderByDescending(o => o.OrderDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalOrders = totalItems;

            return View(orders);
        }

        // GET: Admin/OrderManagement/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
            {
                TempData["ErrorMessage"] = "Order not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(order);
        }

        // POST: Admin/OrderManagement/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, OrderStatus newStatus)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                TempData["ErrorMessage"] = "Order not found.";
                return RedirectToAction(nameof(Index));
            }


            order.Status = newStatus;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Order #{id.ToString("D6")} status updated to {newStatus}!";
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}

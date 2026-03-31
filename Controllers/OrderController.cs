using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ASM_FOOD.Data;
using ASM_FOOD.Models.Entities;
using ASM_FOOD.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace ASM_FOOD.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;
        private readonly ILogger<OrderController> _logger;
        private const string CartSessionKey = "ShoppingCart";

        public OrderController(
            ApplicationDbContext context,
            UserManager<User> userManager,
            ILogger<OrderController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: Order/Checkout
        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var cart = GetCart();
            
            if (!cart.Any())
            {
                TempData["ErrorMessage"] = "Giỏ hàng trống. Vui lòng thêm sản phẩm trước khi thanh toán.";
                return RedirectToAction("Index", "Product");
            }

            var user = await _userManager.GetUserAsync(User);
            
            var model = new CheckoutViewModel
            {
                DeliveryAddress = user?.Address ?? string.Empty,
                Cart = new CartViewModel
                {
                    Items = cart
                }
            };

            return View(model);
        }

        // POST: Order/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Cart = new CartViewModel { Items = GetCart() };
                return View(model);
            }

            var cart = GetCart();
            
            if (!cart.Any())
            {
                TempData["ErrorMessage"] = "Giỏ hàng trống.";
                return RedirectToAction("Index", "Product");
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Validate stock
            foreach (var item in cart)
            {
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product == null || product.Stock < item.Quantity)
                {
                    ModelState.AddModelError("", $"Sản phẩm {item.ProductName} không đủ hàng trong kho.");
                    model.Cart = new CartViewModel { Items = cart };
                    return View(model);
                }
            }

            // Calculate total
            decimal subtotal = cart.Sum(i => i.SubTotal);
            decimal shippingFee = subtotal >= 200000 ? 0 : 30000;
            decimal total = subtotal + shippingFee;

            // Create order
            var order = new Order
            {
                UserId = user.Id,
                OrderDate = DateTime.Now,
                TotalAmount = total,
                Status = OrderStatus.Pending,
                DeliveryAddress = model.DeliveryAddress,
                Notes = model.Notes,
                PaymentMethod = model.PaymentMethod ?? "COD"
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Create order details and update stock
            foreach (var item in cart)
            {
                var orderDetail = new OrderDetail
                {
                    OrderId = order.OrderId,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Price,
                    SubTotal = item.SubTotal
                };

                _context.OrderDetails.Add(orderDetail);

                // Update stock
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product != null)
                {
                    product.Stock -= item.Quantity;
                }
            }

            await _context.SaveChangesAsync();

            // Clear cart
            HttpContext.Session.Remove(CartSessionKey);

            return RedirectToAction("Confirmation", new { id = order.OrderId });
        }

        // GET: Order/Confirmation/{id}
        [HttpGet]
        public async Task<IActionResult> Confirmation(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
            {
                return NotFound();
            }

            // Verify user owns this order
            var user = await _userManager.GetUserAsync(User);
            if (order.UserId != user?.Id)
            {
                return Forbid();
            }

            return View(order);
        }

        // GET: Order/MyOrders
        [HttpGet]
        public async Task<IActionResult> MyOrders(string? status, int page = 1, int pageSize = 10)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var query = _context.Orders
                .Include(o => o.OrderDetails)
                .Where(o => o.UserId == user.Id);

            // Filter by status
            if (!string.IsNullOrEmpty(status) && Enum.TryParse<OrderStatus>(status, out var orderStatus))
            {
                query = query.Where(o => o.Status == orderStatus);
            }

            // Pagination
            var totalOrders = await query.CountAsync();
            var orders = await query
                .OrderByDescending(o => o.OrderDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentStatus = status;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalOrders / (double)pageSize);

            return View(orders);
        }

        // GET: Order/OrderDetails/{id}
        [HttpGet]
        public async Task<IActionResult> OrderDetails(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
            {
                return NotFound();
            }

            // Verify user owns this order
            var user = await _userManager.GetUserAsync(User);
            if (order.UserId != user?.Id)
            {
                return Forbid();
            }

            return View(order);
        }

        // POST: Order/CancelOrder/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
            {
                return NotFound();
            }

            // Verify user owns this order
            var user = await _userManager.GetUserAsync(User);
            if (order.UserId != user?.Id)
            {
                return Forbid();
            }

            // Only allow cancel if pending
            if (order.Status != OrderStatus.Pending)
            {
                TempData["ErrorMessage"] = "Chỉ có thể hủy đơn hàng đang chờ xử lý.";
                return RedirectToAction("OrderDetails", new { id });
            }

            order.Status = OrderStatus.Cancelled;

            // Restore stock
            foreach (var detail in order.OrderDetails)
            {
                var product = await _context.Products.FindAsync(detail.ProductId);
                if (product != null)
                {
                    product.Stock += detail.Quantity;
                }
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đơn hàng đã được hủy thành công.";
            return RedirectToAction("OrderDetails", new { id });
        }

        // Helper method
        private List<CartItemViewModel> GetCart()
        {
            var cartJson = HttpContext.Session.GetString(CartSessionKey);
            if (string.IsNullOrEmpty(cartJson))
            {
                return new List<CartItemViewModel>();
            }

            return JsonSerializer.Deserialize<List<CartItemViewModel>>(cartJson) ?? new List<CartItemViewModel>();
        }
    }
}

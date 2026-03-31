using Microsoft.AspNetCore.Mvc;
using ASM_FOOD.Data;
using ASM_FOOD.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace ASM_FOOD.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CartController> _logger;
        private const string CartSessionKey = "ShoppingCart";

        public CartController(ApplicationDbContext context, ILogger<CartController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Cart/Index
        public IActionResult Index()
        {
            var cart = GetCart();
            return View(cart);
        }

        // POST: Cart/AddToCart
        [HttpPost]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartRequest request)
        {
            try
            {
                var product = await _context.Products.FindAsync(request.ProductId);
                
                if (product == null || !product.IsActive)
                {
                    return Json(new { success = false, message = "Sản phẩm không tồn tại" });
                }

                if (product.Stock < request.Quantity)
                {
                    return Json(new { success = false, message = "Không đủ hàng trong kho" });
                }

                var cart = GetCart();
                var existingItem = cart.FirstOrDefault(item => item.ProductId == request.ProductId);

                if (existingItem != null)
                {
                    existingItem.Quantity += request.Quantity;
                }
                else
                {
                    cart.Add(new CartItemViewModel
                    {
                        ProductId = product.ProductId,
                        ProductName = product.Name,
                        ImageUrl = product.ImageUrl,
                        Price = product.Price,
                        Quantity = request.Quantity
                    });
                }

                SaveCart(cart);

                return Json(new { success = true, message = "Đã thêm vào giỏ hàng", count = cart.Count });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding to cart");
                return Json(new { success = false, message = "Có lỗi xảy ra" });
            }
        }

        // POST: Cart/UpdateCart
        [HttpPost]
        public IActionResult UpdateCart([FromBody] UpdateCartRequest request)
        {
            try
            {
                var cart = GetCart();
                var item = cart.FirstOrDefault(i => i.ProductId == request.ProductId);

                if (item != null)
                {
                    if (request.Quantity <= 0)
                    {
                        cart.Remove(item);
                    }
                    else
                    {
                        item.Quantity = request.Quantity;
                    }

                    SaveCart(cart);
                    return Json(new { success = true, count = cart.Count, total = cart.Sum(i => i.SubTotal) });
                }

                return Json(new { success = false, message = "Sản phẩm không có trong giỏ hàng" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating cart");
                return Json(new { success = false, message = "Có lỗi xảy ra" });
            }
        }

        // POST: Cart/RemoveFromCart
        [HttpPost]
        public IActionResult RemoveFromCart([FromBody] RemoveFromCartRequest request)
        {
            try
            {
                var cart = GetCart();
                var item = cart.FirstOrDefault(i => i.ProductId == request.ProductId);

                if (item != null)
                {
                    cart.Remove(item);
                    SaveCart(cart);
                    return Json(new { success = true, count = cart.Count, total = cart.Sum(i => i.SubTotal) });
                }

                return Json(new { success = false, message = "Sản phẩm không có trong giỏ hàng" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing from cart");
                return Json(new { success = false, message = "Có lỗi xảy ra" });
            }
        }

        // GET: Cart/GetCartCount
        [HttpGet]
        public IActionResult GetCartCount()
        {
            var cart = GetCart();
            return Json(new { count = cart.Sum(i => i.Quantity) });
        }

        // POST: Cart/ClearCart
        [HttpPost]
        public IActionResult ClearCart()
        {
            HttpContext.Session.Remove(CartSessionKey);
            return Json(new { success = true });
        }

        // Helper methods
        private List<CartItemViewModel> GetCart()
        {
            var cartJson = HttpContext.Session.GetString(CartSessionKey);
            if (string.IsNullOrEmpty(cartJson))
            {
                return new List<CartItemViewModel>();
            }

            return JsonSerializer.Deserialize<List<CartItemViewModel>>(cartJson) ?? new List<CartItemViewModel>();
        }

        private void SaveCart(List<CartItemViewModel> cart)
        {
            var cartJson = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString(CartSessionKey, cartJson);
        }
    }

    // Request models
    public class AddToCartRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; } = 1;
    }

    public class UpdateCartRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public class RemoveFromCartRequest
    {
        public int ProductId { get; set; }
    }
}

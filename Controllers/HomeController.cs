using Microsoft.AspNetCore.Mvc;
using ASM_FOOD.Data;
using ASM_FOOD.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ASM_FOOD.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            // Get featured categories
            var categories = await _context.Categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync();

            // Get featured products
            var featuredProducts = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive && p.Stock > 0)
                .OrderByDescending(p => p.ProductId)
                .Take(12)
                .ToListAsync();

            // Get combo deals
            var combos = await _context.Combos
                .Where(c => c.IsActive && c.ValidTo >= DateTime.Now)
                .OrderByDescending(c => c.ComboId)
                .Take(6)
                .ToListAsync();

            ViewBag.Categories = categories;
            ViewBag.FeaturedProducts = featuredProducts;
            ViewBag.Combos = combos;

            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}

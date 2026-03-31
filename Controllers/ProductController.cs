using Microsoft.AspNetCore.Mvc;
using ASM_FOOD.Data;
using ASM_FOOD.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ASM_FOOD.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ProductController> _logger;

        public ProductController(ApplicationDbContext context, ILogger<ProductController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Product/Index
        public async Task<IActionResult> Index(int? category, string? theme, decimal? minPrice, decimal? maxPrice, string? sortBy, int page = 1)
        {
            int pageSize = 12;
            
            var query = _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive && p.Stock > 0);

            // Filter by category
            if (category.HasValue)
            {
                query = query.Where(p => p.CategoryId == category.Value);
                ViewBag.SelectedCategory = await _context.Categories.FindAsync(category.Value);
            }

            // Filter by theme
            if (!string.IsNullOrEmpty(theme))
            {
                query = query.Where(p => p.Theme == theme);
                ViewBag.SelectedTheme = theme;
            }

            // Filter by price range
            if (minPrice.HasValue)
            {
                query = query.Where(p => p.Price >= minPrice.Value);
            }
            if (maxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= maxPrice.Value);
            }

            // Sorting
            query = sortBy switch
            {
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                "name" => query.OrderBy(p => p.Name),
                _ => query.OrderByDescending(p => p.ProductId) // Default: newest first
            };

            // Pagination
            var totalItems = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var products = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // ViewBag data for filters
            ViewBag.Categories = await _context.Categories.Where(c => c.IsActive).ToListAsync();
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.SortBy = sortBy;

            return View(products);
        }

        // GET: Product/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.ComboProducts)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
            {
                return NotFound();
            }

            // Get related products (same category)
            var relatedProducts = await _context.Products
                .Where(p => p.CategoryId == product.CategoryId && p.ProductId != id && p.IsActive)
                .Take(4)
                .ToListAsync();

            ViewBag.RelatedProducts = relatedProducts;

            return View(product);
        }

        // GET: Product/Search
        public async Task<IActionResult> Search(string keyword, int page = 1)
        {
            int pageSize = 12;

            if (string.IsNullOrWhiteSpace(keyword))
            {
                return RedirectToAction(nameof(Index));
            }

            var query = _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive && p.Stock > 0 &&
                           (p.Name.Contains(keyword) || 
                            p.Description.Contains(keyword) ||
                            p.Category.Name.Contains(keyword)));

            var totalItems = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var products = await query
                .OrderByDescending(p => p.ProductId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.Keyword = keyword;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.Categories = await _context.Categories.Where(c => c.IsActive).ToListAsync();

            return View("Index", products);
        }

        // GET: Product/Combos
        public async Task<IActionResult> Combos(int page = 1)
        {
            int pageSize = 9;

            var query = _context.Combos
                .Where(c => c.IsActive && c.ValidTo >= DateTime.Now);

            var totalItems = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var combos = await query
                .OrderByDescending(c => c.ComboId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View(combos);
        }

        // GET: Product/ComboDetails/5
        public async Task<IActionResult> ComboDetails(int id)
        {
            var combo = await _context.Combos
                .Include(c => c.ComboProducts)
                    .ThenInclude(cp => cp.Product)
                        .ThenInclude(p => p.Category)
                .FirstOrDefaultAsync(c => c.ComboId == id);

            if (combo == null)
            {
                return NotFound();
            }

            return View(combo);
        }

        // GET: Product/Sale - Products on sale
        public async Task<IActionResult> Sale(int page = 1)
        {
            int pageSize = 12;

            // Products with low stock or special theme
            var query = _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive && (p.Stock < 10 || p.Theme == "Spicy" || p.Theme == "Premium"));

            var totalItems = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var products = await query
                .OrderBy(p => p.Stock)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.Categories = await _context.Categories.Where(c => c.IsActive).ToListAsync();

            return View("Index", products);
        }
    }
}

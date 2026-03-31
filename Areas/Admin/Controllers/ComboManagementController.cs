using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ASM_FOOD.Data;
using ASM_FOOD.Models.Entities;

namespace ASM_FOOD.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ComboManagementController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ComboManagementController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/ComboManagement
        public async Task<IActionResult> Index()
        {
            var combos = await _context.Combos
                .Include(c => c.ComboProducts)
                    .ThenInclude(cp => cp.Product)
                .OrderByDescending(c => c.ComboId)
                .ToListAsync();

            return View(combos);
        }

        // GET: Admin/ComboManagement/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Products = await _context.Products
                .Where(p => p.IsActive)
                .OrderBy(p => p.Name)
                .ToListAsync();

            return View();
        }

        // POST: Admin/ComboManagement/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Combo combo, int[] selectedProducts, IFormFile? imageFile)
        {
            if (selectedProducts == null || selectedProducts.Length == 0)
            {
                ModelState.AddModelError("", "Vui lòng chọn ít nhất 1 sản phẩm cho combo.");
            }

            if (combo.ValidFrom >= combo.ValidTo)
            {
                ModelState.AddModelError("", "Ngày bắt đầu phải nhỏ hơn ngày kết thúc.");
            }

            if (ModelState.IsValid)
            {
                // Handle image upload
                if (imageFile != null && imageFile.Length > 0)
                {
                    var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
                    Directory.CreateDirectory(uploadsPath);

                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    var filePath = Path.Combine(uploadsPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    combo.ImageUrl = "~/images/" + fileName;
                }

                _context.Combos.Add(combo);
                await _context.SaveChangesAsync();

                // Add combo products
                foreach (var productId in selectedProducts)
                {
                    var comboProduct = new ComboProduct
                    {
                        ComboId = combo.ComboId,
                        ProductId = productId
                    };
                    _context.ComboProducts.Add(comboProduct);
                }

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Combo '{combo.Name}' đã được tạo thành công!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Products = await _context.Products.Where(p => p.IsActive).ToListAsync();
            return View(combo);
        }

        // GET: Admin/ComboManagement/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var combo = await _context.Combos
                .Include(c => c.ComboProducts)
                .FirstOrDefaultAsync(c => c.ComboId == id);

            if (combo == null)
            {
                TempData["ErrorMessage"] = "Combo không tồn tại.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Products = await _context.Products
                .Where(p => p.IsActive)
                .OrderBy(p => p.Name)
                .ToListAsync();

            ViewBag.SelectedProducts = combo.ComboProducts?.Select(cp => cp.ProductId).ToArray() ?? Array.Empty<int>();

            return View(combo);
        }

        // POST: Admin/ComboManagement/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Combo combo, int[] selectedProducts, IFormFile? imageFile)
        {
            if (id != combo.ComboId)
            {
                return NotFound();
            }

            if (selectedProducts == null || selectedProducts.Length == 0)
            {
                ModelState.AddModelError("", "Vui lòng chọn ít nhất 1 sản phẩm cho combo.");
            }

            if (combo.ValidFrom >= combo.ValidTo)
            {
                ModelState.AddModelError("", "Ngày bắt đầu phải nhỏ hơn ngày kết thúc.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingCombo = await _context.Combos
                        .Include(c => c.ComboProducts)
                        .FirstOrDefaultAsync(c => c.ComboId == id);

                    if (existingCombo == null)
                    {
                        return NotFound();
                    }

                    // Update combo properties
                    existingCombo.Name = combo.Name;
                    existingCombo.Description = combo.Description;
                    existingCombo.DiscountPrice = combo.DiscountPrice;
                    existingCombo.ValidFrom = combo.ValidFrom;
                    existingCombo.ValidTo = combo.ValidTo;
                    existingCombo.IsActive = combo.IsActive;

                    // Handle image upload
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
                        Directory.CreateDirectory(uploadsPath);

                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                        var filePath = Path.Combine(uploadsPath, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(stream);
                        }

                        existingCombo.ImageUrl = "~/images/" + fileName;
                    }

                    // Update combo products
                    _context.ComboProducts.RemoveRange(existingCombo.ComboProducts);
                    
                    foreach (var productId in selectedProducts)
                    {
                        var comboProduct = new ComboProduct
                        {
                            ComboId = existingCombo.ComboId,
                            ProductId = productId
                        };
                        _context.ComboProducts.Add(comboProduct);
                    }

                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = $"Combo '{existingCombo.Name}' đã được cập nhật!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.Combos.AnyAsync(c => c.ComboId == id))
                    {
                        return NotFound();
                    }
                    throw;
                }
            }

            ViewBag.Products = await _context.Products.Where(p => p.IsActive).ToListAsync();
            ViewBag.SelectedProducts = selectedProducts;
            return View(combo);
        }

        // GET: Admin/ComboManagement/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var combo = await _context.Combos
                .Include(c => c.ComboProducts)
                    .ThenInclude(cp => cp.Product)
                .FirstOrDefaultAsync(c => c.ComboId == id);

            if (combo == null)
            {
                TempData["ErrorMessage"] = "Combo không tồn tại.";
                return RedirectToAction(nameof(Index));
            }

            return View(combo);
        }

        // POST: Admin/ComboManagement/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var combo = await _context.Combos.FindAsync(id);
            if (combo != null)
            {
                _context.Combos.Remove(combo);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Combo '{combo.Name}' đã được xóa thành công!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}

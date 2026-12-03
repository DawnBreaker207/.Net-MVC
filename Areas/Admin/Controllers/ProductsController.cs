using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Tutorial.Areas.Admin.ViewModels;
using Tutorial.Data;
using Tutorial.Models;

namespace Tutorial.Areas.Admin.Controllers;

[Area("Admin")]
public class ProductsController : Controller
{
    private static readonly string[] AllowedImageExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public ProductsController(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    public async Task<IActionResult> Index(string? search, int? categoryId)
    {
        var query = _db.Products.Include(p => p.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim().ToLower();
            query = query.Where(p => p.Name.ToLower().Contains(keyword));
        }

        if (categoryId.HasValue && categoryId.Value > 0)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;
        ViewBag.Categories = new SelectList(await _db.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name", categoryId);

        var items = await query.OrderByDescending(p => p.Id).ToListAsync();
        return View(items);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _db.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null) return NotFound();
        return View(product);
    }

    public async Task<IActionResult> Create()
    {
        var vm = new ProductFormViewModel
        {
            Image = "img/featured/feature-1.jpg",
            Categories = await BuildCategorySelectListAsync()
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel vm)
    {
        ValidateImageFile(vm.ImageFile);
        if (!ModelState.IsValid)
        {
            vm.Categories = await BuildCategorySelectListAsync(vm.CategoryId);
            return View(vm);
        }

        var imagePath = await SaveUploadedImageAsync(vm.ImageFile)
            ?? (string.IsNullOrWhiteSpace(vm.Image) ? "img/featured/feature-1.jpg" : vm.Image.Trim());

        var entity = new Product
        {
            Name = vm.Name.Trim(),
            Price = vm.Price,
            Image = imagePath,
            CategoryId = vm.CategoryId
        };

        _db.Products.Add(entity);
        await _db.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Đã thêm sản phẩm \"{entity.Name}\".";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null) return NotFound();

        var vm = new ProductFormViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Image = product.Image,
            CategoryId = product.CategoryId,
            Categories = await BuildCategorySelectListAsync(product.CategoryId)
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductFormViewModel vm)
    {
        if (id != vm.Id) return BadRequest();

        var product = await _db.Products.FindAsync(id);
        if (product == null) return NotFound();

        ValidateImageFile(vm.ImageFile);
        if (!ModelState.IsValid)
        {
            vm.Image = string.IsNullOrWhiteSpace(vm.Image) ? product.Image : vm.Image;
            vm.Categories = await BuildCategorySelectListAsync(vm.CategoryId);
            return View(vm);
        }

        var uploadedPath = await SaveUploadedImageAsync(vm.ImageFile);
        product.Name = vm.Name.Trim();
        product.Price = vm.Price;
        product.CategoryId = vm.CategoryId;
        if (uploadedPath != null)
        {
            product.Image = uploadedPath;
        }
        else if (!string.IsNullOrWhiteSpace(vm.Image))
        {
            product.Image = vm.Image.Trim();
        }

        await _db.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Đã cập nhật sản phẩm \"{product.Name}\".";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var product = await _db.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null) return NotFound();
        return View(product);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null) return NotFound();

        _db.Products.Remove(product);
        await _db.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Đã xóa sản phẩm \"{product.Name}\".";
        return RedirectToAction(nameof(Index));
    }

    private async Task<SelectList> BuildCategorySelectListAsync(int? selectedId = null)
    {
        var categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
        return new SelectList(categories, "Id", "Name", selectedId);
    }

    private void ValidateImageFile(IFormFile? file)
    {
        if (file == null || file.Length == 0) return;

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedImageExtensions.Contains(ext))
        {
            ModelState.AddModelError(nameof(ProductFormViewModel.ImageFile),
                "Ảnh phải có định dạng .jpg, .jpeg, .png hoặc .webp.");
        }
    }

    private async Task<string?> SaveUploadedImageAsync(IFormFile? file)
    {
        if (file == null || file.Length == 0) return null;

        var uploadDir = Path.Combine(_env.WebRootPath, "img", "products");
        Directory.CreateDirectory(uploadDir);

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(uploadDir, fileName);

        await using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"img/products/{fileName}";
    }
}

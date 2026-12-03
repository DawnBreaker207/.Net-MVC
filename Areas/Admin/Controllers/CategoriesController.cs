using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tutorial.Areas.Admin.ViewModels;
using Tutorial.Data;
using Tutorial.Models;

namespace Tutorial.Areas.Admin.Controllers;

[Area("Admin")]
public class CategoriesController : Controller
{
    private readonly AppDbContext _db;

    public CategoriesController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var items = await _db.Categories
            .Select(c => new CategorySummaryItem
            {
                Id = c.Id,
                Name = c.Name,
                ProductCount = c.Products.Count
            })
            .OrderBy(c => c.Id)
            .ToListAsync();

        return View(items);
    }

    public IActionResult Create()
    {
        return View(new Category());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category model)
    {
        if (!ModelState.IsValid) return View(model);

        model.Name = model.Name.Trim();
        _db.Categories.Add(model);
        await _db.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Đã thêm danh mục \"{model.Name}\".";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category == null) return NotFound();
        return View(category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Category model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);

        var category = await _db.Categories.FindAsync(id);
        if (category == null) return NotFound();

        category.Name = model.Name.Trim();
        await _db.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Đã cập nhật danh mục \"{category.Name}\".";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var category = await _db.Categories
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null) return NotFound();
        return View(category);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var category = await _db.Categories
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null) return NotFound();

        if (category.Products.Count > 0)
        {
            TempData["ErrorMessage"] = $"Không thể xóa \"{category.Name}\" vì vẫn còn {category.Products.Count} sản phẩm thuộc danh mục này.";
            return RedirectToAction(nameof(Index));
        }

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Đã xóa danh mục \"{category.Name}\".";
        return RedirectToAction(nameof(Index));
    }
}

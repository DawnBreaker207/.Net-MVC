using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tutorial.Areas.Admin.ViewModels;
using Tutorial.Data;
using Tutorial.Models;
using Tutorial.Models.Authentication;

namespace Tutorial.Areas.Admin.Controllers;

[Area("Admin")]
[Authentication(RequireAdmin = true)]
public class CategoriesController : Controller
{
    private readonly QlbanVaLiContext _db;

    public CategoriesController(QlbanVaLiContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var items = await _db.TLoaiSps
            .AsNoTracking()
            .Where(c => c.MaLoai != "string")
            .Select(c => new CategorySummaryItem
            {
                MaLoai = c.MaLoai,
                Name = c.Loai ?? c.MaLoai,
                ProductCount = c.TDanhMucSps.Count
            })
            .OrderBy(c => c.Name)
            .ToListAsync();

        return View(items);
    }

    public IActionResult Create()
    {
        return View(new TLoaiSp());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TLoaiSp model)
    {
        model.MaLoai = (model.MaLoai ?? string.Empty).Trim();
        model.Loai = model.Loai?.Trim();

        if (string.IsNullOrWhiteSpace(model.MaLoai))
            ModelState.AddModelError(nameof(model.MaLoai), "Vui lòng nhập mã loại sản phẩm.");
        if (string.IsNullOrWhiteSpace(model.Loai))
            ModelState.AddModelError(nameof(model.Loai), "Vui lòng nhập tên loại sản phẩm.");
        if (await _db.TLoaiSps.AnyAsync(c => c.MaLoai == model.MaLoai))
            ModelState.AddModelError(nameof(model.MaLoai), "Mã loại sản phẩm đã tồn tại.");

        if (!ModelState.IsValid) return View(model);

        _db.TLoaiSps.Add(model);
        await _db.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Đã thêm loại sản phẩm \"{model.Loai}\".";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(string id)
    {
        var category = await _db.TLoaiSps.FindAsync(id);
        if (category == null) return NotFound();
        return View(category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, TLoaiSp model)
    {
        if (id != model.MaLoai) return BadRequest();
        if (string.IsNullOrWhiteSpace(model.Loai))
            ModelState.AddModelError(nameof(model.Loai), "Vui lòng nhập tên loại sản phẩm.");
        if (!ModelState.IsValid) return View(model);

        var category = await _db.TLoaiSps.FindAsync(id);
        if (category == null) return NotFound();

        category.Loai = model.Loai!.Trim();
        await _db.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Đã cập nhật loại sản phẩm \"{category.Loai}\".";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(string id)
    {
        var category = await _db.TLoaiSps
            .Include(c => c.TDanhMucSps)
            .FirstOrDefaultAsync(c => c.MaLoai == id);

        if (category == null) return NotFound();
        return View(category);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var category = await _db.TLoaiSps
            .Include(c => c.TDanhMucSps)
            .FirstOrDefaultAsync(c => c.MaLoai == id);

        if (category == null) return NotFound();

        if (category.TDanhMucSps.Count > 0)
        {
            TempData["ErrorMessage"] = $"Không thể xóa \"{category.Loai}\" vì vẫn còn {category.TDanhMucSps.Count} sản phẩm thuộc loại này.";
            return RedirectToAction(nameof(Index));
        }

        _db.TLoaiSps.Remove(category);
        await _db.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Đã xóa loại sản phẩm \"{category.Loai}\".";
        return RedirectToAction(nameof(Index));
    }
}

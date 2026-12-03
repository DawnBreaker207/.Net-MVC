using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Tutorial.Areas.Admin.ViewModels;
using Tutorial.Data;
using Tutorial.Models;
using Tutorial.Models.Authentication;
using Tutorial.ViewModels;

namespace Tutorial.Areas.Admin.Controllers;

[Area("Admin")]
[Authentication(RequireAdmin = true)]
public class ProductsController : Controller
{
    private static readonly string[] AllowedImageExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    private readonly QlbanVaLiContext _db;
    private readonly IWebHostEnvironment _env;

    public ProductsController(QlbanVaLiContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    public async Task<IActionResult> Index(string? search, string? maLoai, int? page)
    {
        const int pageSize = 10;
        int pageNumber = page is null or < 1 ? 1 : page.Value;

        var query = _db.TDanhMucSps
            .AsNoTracking()
            .Include(p => p.MaLoaiNavigation)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim().ToLower();
            query = query.Where(p =>
                (p.TenSp != null && p.TenSp.ToLower().Contains(keyword)) ||
                p.MaSp.ToLower().Contains(keyword));
        }

        if (!string.IsNullOrWhiteSpace(maLoai))
        {
            var key = maLoai.Trim();
            query = query.Where(p => p.MaLoai == key);
        }

        ViewBag.Search = search;
        ViewBag.MaLoai = maLoai;
        ViewBag.Categories = new SelectList(
            await _db.TLoaiSps.AsNoTracking().Where(c => c.MaLoai != "string").OrderBy(c => c.Loai).ToListAsync(),
            "MaLoai", "Loai", maLoai);

        int totalItems = await query.CountAsync();
        var items = await query
            .OrderBy(p => p.TenSp)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var paged = new PagedResult<TDanhMucSp>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalItems = totalItems
        };

        return View(paged);
    }

    public async Task<IActionResult> Details(string id)
    {
        var product = await _db.TDanhMucSps
            .AsNoTracking()
            .Include(p => p.MaLoaiNavigation)
            .Include(p => p.MaHangSxNavigation)
            .Include(p => p.MaChatLieuNavigation)
            .Include(p => p.MaNuocSxNavigation)
            .Include(p => p.MaDtNavigation)
            .FirstOrDefaultAsync(p => p.MaSp == id);

        if (product == null) return NotFound();
        return View(product);
    }

    public async Task<IActionResult> Create()
    {
        var vm = new ProductFormViewModel();
        await PopulateSelectListsAsync(vm);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel vm)
    {
        vm.MaSp = (vm.MaSp ?? string.Empty).Trim();
        if (await _db.TDanhMucSps.AnyAsync(p => p.MaSp == vm.MaSp))
        {
            ModelState.AddModelError(nameof(vm.MaSp), "Mã sản phẩm đã tồn tại.");
        }

        ValidateImageFile(vm.ImageFile);
        if (!ModelState.IsValid)
        {
            await PopulateSelectListsAsync(vm);
            return View(vm);
        }

        var uploadedFile = await SaveUploadedImageAsync(vm.ImageFile);
        var entity = new TDanhMucSp
        {
            MaSp = vm.MaSp,
            TenSp = vm.TenSp.Trim(),
            GiaNhoNhat = vm.GiaNhoNhat,
            GiaLonNhat = vm.GiaLonNhat ?? vm.GiaNhoNhat,
            AnhDaiDien = uploadedFile ?? vm.AnhDaiDien?.Trim(),
            GioiThieuSp = vm.GioiThieuSp?.Trim(),
            MaLoai = vm.MaLoai,
            MaChatLieu = vm.MaChatLieu,
            MaHangSx = vm.MaHangSx,
            MaNuocSx = vm.MaNuocSx,
            MaDt = vm.MaDt
        };

        _db.TDanhMucSps.Add(entity);
        await _db.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Đã thêm sản phẩm \"{entity.TenSp}\".";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(string id)
    {
        var product = await _db.TDanhMucSps.FindAsync(id);
        if (product == null) return NotFound();

        var vm = new ProductFormViewModel
        {
            MaSp = product.MaSp,
            TenSp = product.TenSp ?? string.Empty,
            GiaNhoNhat = product.GiaNhoNhat,
            GiaLonNhat = product.GiaLonNhat,
            AnhDaiDien = product.AnhDaiDien,
            GioiThieuSp = product.GioiThieuSp,
            MaLoai = product.MaLoai,
            MaChatLieu = product.MaChatLieu,
            MaHangSx = product.MaHangSx,
            MaNuocSx = product.MaNuocSx,
            MaDt = product.MaDt
        };
        await PopulateSelectListsAsync(vm);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, ProductFormViewModel vm)
    {
        if (id != vm.MaSp) return BadRequest();

        var product = await _db.TDanhMucSps.FindAsync(id);
        if (product == null) return NotFound();

        ValidateImageFile(vm.ImageFile);
        if (!ModelState.IsValid)
        {
            vm.AnhDaiDien = string.IsNullOrWhiteSpace(vm.AnhDaiDien) ? product.AnhDaiDien : vm.AnhDaiDien;
            await PopulateSelectListsAsync(vm);
            return View(vm);
        }

        var uploadedFile = await SaveUploadedImageAsync(vm.ImageFile);
        product.TenSp = vm.TenSp.Trim();
        product.GiaNhoNhat = vm.GiaNhoNhat;
        product.GiaLonNhat = vm.GiaLonNhat ?? vm.GiaNhoNhat;
        product.GioiThieuSp = vm.GioiThieuSp?.Trim();
        product.MaLoai = vm.MaLoai;
        product.MaChatLieu = vm.MaChatLieu;
        product.MaHangSx = vm.MaHangSx;
        product.MaNuocSx = vm.MaNuocSx;
        product.MaDt = vm.MaDt;

        if (uploadedFile != null)
        {
            product.AnhDaiDien = uploadedFile;
        }
        else if (!string.IsNullOrWhiteSpace(vm.AnhDaiDien))
        {
            product.AnhDaiDien = vm.AnhDaiDien.Trim();
        }

        await _db.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Đã cập nhật sản phẩm \"{product.TenSp}\".";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(string id)
    {
        var product = await _db.TDanhMucSps
            .AsNoTracking()
            .Include(p => p.MaLoaiNavigation)
            .FirstOrDefaultAsync(p => p.MaSp == id);

        if (product == null) return NotFound();
        return View(product);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var hasChiTiet = await _db.TChiTietSanPhams.AnyAsync(c => c.MaSp == id);
        if (hasChiTiet)
        {
            TempData["ErrorMessage"] = "Không xóa được sản phẩm này vì đã có chi tiết sản phẩm (tChiTietSanPham).";
            return RedirectToAction(nameof(Index));
        }

        var anhSps = await _db.TAnhSps.Where(a => a.MaSp == id).ToListAsync();
        if (anhSps.Count > 0) _db.TAnhSps.RemoveRange(anhSps);

        var product = await _db.TDanhMucSps.FindAsync(id);
        if (product == null) return NotFound();

        _db.TDanhMucSps.Remove(product);
        await _db.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Đã xóa sản phẩm \"{product.TenSp}\".";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateSelectListsAsync(ProductFormViewModel vm)
    {
        vm.LoaiSps = new SelectList(
            await _db.TLoaiSps.AsNoTracking().Where(c => c.MaLoai != "string").OrderBy(c => c.Loai).ToListAsync(),
            "MaLoai", "Loai", vm.MaLoai);
        vm.ChatLieus = new SelectList(
            await _db.TChatLieus.AsNoTracking().OrderBy(c => c.ChatLieu).ToListAsync(),
            "MaChatLieu", "ChatLieu", vm.MaChatLieu);
        vm.HangSxs = new SelectList(
            await _db.THangSxes.AsNoTracking().OrderBy(c => c.HangSx).ToListAsync(),
            "MaHangSx", "HangSx", vm.MaHangSx);
        vm.NuocSxs = new SelectList(
            await _db.TQuocGia.AsNoTracking().OrderBy(c => c.TenNuoc).ToListAsync(),
            "MaNuoc", "TenNuoc", vm.MaNuocSx);
        vm.LoaiDts = new SelectList(
            await _db.TLoaiDts.AsNoTracking().OrderBy(c => c.TenLoai).ToListAsync(),
            "MaDt", "TenLoai", vm.MaDt);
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

        var uploadDir = Path.Combine(_env.WebRootPath, "ProductsImages");
        Directory.CreateDirectory(uploadDir);

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(uploadDir, fileName);

        await using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream);

        return fileName;
    }
}

using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tutorial.Data;
using Tutorial.Models;
using Tutorial.ViewModels;

namespace Tutorial.Controllers;

public class HomeController : Controller
{
    private readonly QlbanVaLiContext _db;

    public HomeController(QlbanVaLiContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(int? page, string? search)
    {
        const int pageSize = 8;
        int pageNumber = page is null or < 1 ? 1 : page.Value;

        var query = _db.TDanhMucSps
            .AsNoTracking()
            .Include(p => p.MaLoaiNavigation)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim().ToLower();
            query = query.Where(p => p.TenSp != null && p.TenSp.ToLower().Contains(keyword));
        }

        int totalItems = await query.CountAsync();
        var items = await query
            .OrderBy(p => p.TenSp)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        ViewBag.Search = search;
        var model = new PagedResult<TDanhMucSp>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalItems = totalItems
        };

        return View(model);
    }

    public async Task<IActionResult> ProductsByCategory(string maLoai, int? page)
    {
        const int pageSize = 8;
        int pageNumber = page is null or < 1 ? 1 : page.Value;
        var key = (maLoai ?? string.Empty).Trim();

        var category = await _db.TLoaiSps.AsNoTracking().FirstOrDefaultAsync(c => c.MaLoai == key);
        if (category == null) return NotFound();

        var query = _db.TDanhMucSps
            .AsNoTracking()
            .Include(p => p.MaLoaiNavigation)
            .Where(p => p.MaLoai == key);

        int totalItems = await query.CountAsync();
        var items = await query
            .OrderBy(p => p.TenSp)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        ViewBag.MaLoai = key;
        ViewBag.CategoryName = category.Loai ?? key;

        var model = new PagedResult<TDanhMucSp>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalItems = totalItems
        };

        return View(model);
    }

    public async Task<IActionResult> Shop(string? maLoai, string? search, int? page)
    {
        const int pageSize = 9;
        int pageNumber = page is null or < 1 ? 1 : page.Value;

        var query = _db.TDanhMucSps
            .AsNoTracking()
            .Include(p => p.MaLoaiNavigation)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(maLoai))
        {
            var key = maLoai.Trim();
            query = query.Where(p => p.MaLoai == key);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim().ToLower();
            query = query.Where(p => p.TenSp != null && p.TenSp.ToLower().Contains(keyword));
        }

        int totalItems = await query.CountAsync();
        var items = await query
            .OrderBy(p => p.TenSp)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        ViewBag.MaLoai = maLoai;
        ViewBag.Search = search;

        var model = new PagedResult<TDanhMucSp>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalItems = totalItems
        };

        return View(model);
    }

    public async Task<IActionResult> ShopDetails(string? maSp)
    {
        TDanhMucSp? product;
        if (!string.IsNullOrWhiteSpace(maSp))
        {
            var key = maSp.Trim();
            product = await _db.TDanhMucSps
                .AsNoTracking()
                .Include(p => p.MaLoaiNavigation)
                .Include(p => p.MaHangSxNavigation)
                .Include(p => p.MaChatLieuNavigation)
                .Include(p => p.MaNuocSxNavigation)
                .FirstOrDefaultAsync(p => p.MaSp == key);
        }
        else
        {
            product = await _db.TDanhMucSps
                .AsNoTracking()
                .Include(p => p.MaLoaiNavigation)
                .Include(p => p.MaHangSxNavigation)
                .Include(p => p.MaChatLieuNavigation)
                .Include(p => p.MaNuocSxNavigation)
                .OrderBy(p => p.TenSp)
                .FirstOrDefaultAsync();
        }

        if (product == null) return NotFound();

        var images = await _db.TAnhSps
            .AsNoTracking()
            .Where(a => a.MaSp == product.MaSp)
            .OrderBy(a => a.ViTri)
            .ToListAsync();

        var related = await _db.TDanhMucSps
            .AsNoTracking()
            .Where(p => p.MaLoai == product.MaLoai && p.MaSp != product.MaSp)
            .OrderBy(p => p.TenSp)
            .Take(4)
            .ToListAsync();

        var vm = new ProductDetailViewModel
        {
            Product = product,
            Images = images,
            RelatedProducts = related
        };

        return View(vm);
    }

    public IActionResult Cart()
    {
        return View();
    }

    public IActionResult Checkout()
    {
        return View();
    }

    public IActionResult Blog()
    {
        return View();
    }

    public IActionResult BlogDetails()
    {
        return View();
    }

    public IActionResult Contact()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tutorial.Areas.Admin.ViewModels;
using Tutorial.Data;
using Tutorial.Models.Authentication;

namespace Tutorial.Areas.Admin.Controllers;

[Area("Admin")]
[Authentication(RequireAdmin = true)]
public class HomeController : Controller
{
    private readonly QlbanVaLiContext _db;

    public HomeController(QlbanVaLiContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _db.TDanhMucSps
            .AsNoTracking()
            .Include(p => p.MaLoaiNavigation)
            .OrderByDescending(p => p.MaSp)
            .ToListAsync();

        var pricedProducts = products.Where(p => p.GiaNhoNhat.HasValue).ToList();

        var categories = await _db.TLoaiSps
            .AsNoTracking()
            .Where(c => c.MaLoai != "string")
            .Select(c => new CategorySummaryItem
            {
                MaLoai = c.MaLoai,
                Name = c.Loai ?? c.MaLoai,
                ProductCount = c.TDanhMucSps.Count
            })
            .OrderByDescending(c => c.ProductCount)
            .ThenBy(c => c.Name)
            .ToListAsync();

        var vm = new AdminDashboardViewModel
        {
            TotalProducts = products.Count,
            TotalCategories = categories.Count,
            AveragePrice = pricedProducts.Count > 0 ? Math.Round(pricedProducts.Average(p => p.GiaNhoNhat!.Value), 0) : 0m,
            HighestPrice = pricedProducts.Count > 0 ? pricedProducts.Max(p => p.GiaNhoNhat!.Value) : 0m,
            RecentProducts = products.Take(6).ToList(),
            CategorySummaries = categories
        };

        return View(vm);
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tutorial.Areas.Admin.ViewModels;
using Tutorial.Data;

namespace Tutorial.Areas.Admin.Controllers;

[Area("Admin")]
public class HomeController : Controller
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _db.Products
            .Include(p => p.Category)
            .OrderByDescending(p => p.Id)
            .ToListAsync();

        var categories = await _db.Categories
            .Select(c => new CategorySummaryItem
            {
                Id = c.Id,
                Name = c.Name,
                ProductCount = c.Products.Count
            })
            .OrderByDescending(c => c.ProductCount)
            .ThenBy(c => c.Name)
            .ToListAsync();

        var vm = new AdminDashboardViewModel
        {
            TotalProducts = products.Count,
            TotalCategories = categories.Count,
            AveragePrice = products.Count > 0 ? Math.Round(products.Average(p => p.Price), 2) : 0m,
            HighestPrice = products.Count > 0 ? products.Max(p => p.Price) : 0m,
            RecentProducts = products.Take(6).ToList(),
            CategorySummaries = categories
        };

        return View(vm);
    }
}

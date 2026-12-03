using Tutorial.Models;

namespace Tutorial.Areas.Admin.ViewModels;

public class AdminDashboardViewModel
{
    public int TotalProducts { get; set; }
    public int TotalCategories { get; set; }
    public decimal AveragePrice { get; set; }
    public decimal HighestPrice { get; set; }
    public List<TDanhMucSp> RecentProducts { get; set; } = new();
    public List<CategorySummaryItem> CategorySummaries { get; set; } = new();
}

public class CategorySummaryItem
{
    public string MaLoai { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int ProductCount { get; set; }
}

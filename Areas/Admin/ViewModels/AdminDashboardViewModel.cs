using Tutorial.Models;

namespace Tutorial.Areas.Admin.ViewModels;

public class CategorySummaryItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int ProductCount { get; set; }
}

public class AdminDashboardViewModel
{
    public int TotalProducts { get; set; }
    public int TotalCategories { get; set; }
    public decimal AveragePrice { get; set; }
    public decimal HighestPrice { get; set; }
    public List<Product> RecentProducts { get; set; } = new();
    public List<CategorySummaryItem> CategorySummaries { get; set; } = new();
}

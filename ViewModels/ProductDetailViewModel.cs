using Tutorial.Models;

namespace Tutorial.ViewModels;

public class ProductDetailViewModel
{
    public TDanhMucSp Product { get; set; } = null!;
    public List<TAnhSp> Images { get; set; } = new();
    public List<TDanhMucSp> RelatedProducts { get; set; } = new();
}

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Tutorial.Areas.Admin.ViewModels;

public class ProductFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
    [StringLength(150, ErrorMessage = "Tên sản phẩm tối đa 150 ký tự")]
    [Display(Name = "Tên sản phẩm")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập giá sản phẩm")]
    [Range(0.01, 1000000, ErrorMessage = "Giá phải nằm trong khoảng 0.01 đến 1,000,000")]
    [Display(Name = "Giá ($)")]
    public decimal Price { get; set; }

    [Display(Name = "Đường dẫn ảnh hiện tại")]
    public string Image { get; set; } = string.Empty;

    [Display(Name = "Tải ảnh mới (.jpg, .png, .webp)")]
    public IFormFile? ImageFile { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn danh mục")]
    [Display(Name = "Danh mục")]
    public int CategoryId { get; set; }

    public SelectList? Categories { get; set; }
}

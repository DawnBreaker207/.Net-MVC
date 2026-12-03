using System.ComponentModel.DataAnnotations;

namespace Tutorial.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
    [StringLength(150, ErrorMessage = "Tên sản phẩm tối đa 150 ký tự")]
    [Display(Name = "Tên sản phẩm")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập giá sản phẩm")]
    [Range(0.01, 1000000, ErrorMessage = "Giá phải lớn hơn 0")]
    [Display(Name = "Giá ($)")]
    public decimal Price { get; set; }

    // Duong dan anh trong wwwroot, vd: img/featured/feature-1.jpg
    [Display(Name = "Hình ảnh")]
    public string Image { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn danh mục")]
    [Display(Name = "Danh mục")]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}

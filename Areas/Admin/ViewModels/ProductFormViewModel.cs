using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Tutorial.Areas.Admin.ViewModels;

public class ProductFormViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập mã sản phẩm")]
    [StringLength(25, ErrorMessage = "Mã sản phẩm tối đa 25 ký tự")]
    [Display(Name = "Mã sản phẩm")]
    public string MaSp { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
    [StringLength(150, ErrorMessage = "Tên sản phẩm tối đa 150 ký tự")]
    [Display(Name = "Tên sản phẩm")]
    public string TenSp { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập giá nhỏ nhất")]
    [Range(1, 1000000000, ErrorMessage = "Giá phải lớn hơn 0")]
    [Display(Name = "Giá bán (VNĐ)")]
    public decimal? GiaNhoNhat { get; set; }

    [Display(Name = "Giá lớn nhất (VNĐ)")]
    public decimal? GiaLonNhat { get; set; }

    [Display(Name = "Ảnh đại diện hiện tại")]
    public string? AnhDaiDien { get; set; }

    [Display(Name = "Tải ảnh mới (.jpg, .png, .webp)")]
    public IFormFile? ImageFile { get; set; }

    [Display(Name = "Giới thiệu sản phẩm")]
    public string? GioiThieuSp { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn loại sản phẩm")]
    [Display(Name = "Loại sản phẩm")]
    public string? MaLoai { get; set; }

    [Display(Name = "Chất liệu")]
    public string? MaChatLieu { get; set; }

    [Display(Name = "Hãng sản xuất")]
    public string? MaHangSx { get; set; }

    [Display(Name = "Nước sản xuất")]
    public string? MaNuocSx { get; set; }

    [Display(Name = "Loại đối tượng")]
    public string? MaDt { get; set; }

    public SelectList? LoaiSps { get; set; }
    public SelectList? ChatLieus { get; set; }
    public SelectList? HangSxs { get; set; }
    public SelectList? NuocSxs { get; set; }
    public SelectList? LoaiDts { get; set; }
}

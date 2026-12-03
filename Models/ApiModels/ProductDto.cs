namespace Tutorial.Models.ApiModels;

public class ProductDto
{
    public string MaSp { get; set; } = string.Empty;
    public string TenSp { get; set; } = string.Empty;
    public decimal? GiaNhoNhat { get; set; }
    public string AnhDaiDien { get; set; } = string.Empty;
    public string MaLoai { get; set; } = string.Empty;
}

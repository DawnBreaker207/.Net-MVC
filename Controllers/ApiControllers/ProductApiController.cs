using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tutorial.Data;
using Tutorial.Models.ApiModels;

namespace Tutorial.Controllers.ApiControllers;

[Route("api/[controller]")]
[ApiController]
public class ProductApiController : ControllerBase
{
    private readonly QlbanVaLiContext _db;

    public ProductApiController(QlbanVaLiContext db)
    {
        _db = db;
    }

    // GET: api/productapi
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetAllProducts()
    {
        var products = await _db.TDanhMucSps
            .AsNoTracking()
            .OrderBy(p => p.TenSp)
            .Select(p => new ProductDto
            {
                MaSp = p.MaSp,
                TenSp = p.TenSp ?? string.Empty,
                GiaNhoNhat = p.GiaNhoNhat,
                AnhDaiDien = p.AnhDaiDien ?? string.Empty,
                MaLoai = p.MaLoai ?? string.Empty
            })
            .ToListAsync();

        return Ok(products);
    }

    // GET: api/productapi/{maLoai}
    [HttpGet("{maLoai}")]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetProductsByCategory(string maLoai)
    {
        var key = maLoai.Trim();
        var products = await _db.TDanhMucSps
            .AsNoTracking()
            .Where(p => p.MaLoai == key)
            .OrderBy(p => p.TenSp)
            .Select(p => new ProductDto
            {
                MaSp = p.MaSp,
                TenSp = p.TenSp ?? string.Empty,
                GiaNhoNhat = p.GiaNhoNhat,
                AnhDaiDien = p.AnhDaiDien ?? string.Empty,
                MaLoai = p.MaLoai ?? string.Empty
            })
            .ToListAsync();

        return Ok(products);
    }
}

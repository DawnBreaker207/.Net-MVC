using Microsoft.EntityFrameworkCore;
using Tutorial.Data;
using Tutorial.Models;

namespace Tutorial.Repository;

public class CategoryRepository : ICategoryRepository
{
    private readonly QlbanVaLiContext _db;

    public CategoryRepository(QlbanVaLiContext db)
    {
        _db = db;
    }

    public IEnumerable<TLoaiSp> GetAll()
    {
        return _db.TLoaiSps
            .AsNoTracking()
            .Where(c => c.MaLoai != "string")
            .OrderBy(c => c.Loai)
            .ToList();
    }

    public TLoaiSp? GetById(string maLoai)
    {
        return _db.TLoaiSps.Find(maLoai);
    }

    public TLoaiSp Add(TLoaiSp loaiSp)
    {
        _db.TLoaiSps.Add(loaiSp);
        _db.SaveChanges();
        return loaiSp;
    }

    public TLoaiSp Update(TLoaiSp loaiSp)
    {
        _db.Update(loaiSp);
        _db.SaveChanges();
        return loaiSp;
    }

    public TLoaiSp? Delete(string maLoai)
    {
        var loaiSp = _db.TLoaiSps.Find(maLoai);
        if (loaiSp == null) return null;

        _db.TLoaiSps.Remove(loaiSp);
        _db.SaveChanges();
        return loaiSp;
    }
}

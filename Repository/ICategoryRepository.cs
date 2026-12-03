using Tutorial.Models;

namespace Tutorial.Repository;

public interface ICategoryRepository
{
    IEnumerable<TLoaiSp> GetAll();
    TLoaiSp? GetById(string maLoai);
    TLoaiSp Add(TLoaiSp loaiSp);
    TLoaiSp Update(TLoaiSp loaiSp);
    TLoaiSp? Delete(string maLoai);
}

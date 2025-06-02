using TestWebAPI.Models;
using TestWebAPI.Repository.IBaseRepository;
using TestWebAPI.ViewModels;

namespace TestWebAPI.Repository
{
    public interface IChiTietSanPhamRepository : IBaseRepository<ChiTietSanPham>
    {
        Task<ChiTietSanPham?> GetCTSanPhamByIdSP(int MaSP);

    }
}

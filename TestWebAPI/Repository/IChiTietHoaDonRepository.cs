using TestWebAPI.Models;
using TestWebAPI.Repository.IBaseRepository;

namespace TestWebAPI.Repository
{
    public interface IChiTietHoaDonRepository:IBaseRepository<ChiTietHoaDon>
    {
        Task<ChiTietHoaDon?> GetCTHoaDonById(int MaSP,int MaHD);
    }
}

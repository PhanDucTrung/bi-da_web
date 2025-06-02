using TestWebAPI.Models;
using TestWebAPI.Repository.IBaseRepository;
using TestWebAPI.ViewModels;

namespace TestWebAPI.Repository
{
    public interface IHoaDonRepository: IBaseRepository<HoaDon>
    {
        public Task<HoaDon?> GetHoaDonWithDetailsAsync(int maHoaDon);
        public Task<ShowHoaDonViewModel?> Gethd(int maHoaDon);
        Task<IEnumerable<HoaDonViewModel?>> GetAllBill();
    }
}

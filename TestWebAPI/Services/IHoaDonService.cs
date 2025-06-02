using TestWebAPI.Models;
using TestWebAPI.ViewModels;

namespace TestWebAPI.Services
{
    public interface IHoaDonService
    {
        public Task<string> addHoaDon(int maban);
        public Task<string> AddandUpdateCTHD(CTHDViewModel cTHDViewModel);
        public Task<HoaDon?> ThanhToan(HoaDonViewModel hoaDonViewModel,int id);

        public Task<HoaDon?> GetHoaDonWithDetailsAsync(int maHoaDon);
        public Task<ShowHoaDonViewModel?> gethd(int maHoaDon);
        public Task<IEnumerable<HoaDonViewModel?>> GetAllBill();
    }
}

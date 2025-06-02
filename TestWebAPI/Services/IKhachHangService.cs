using TestWebAPI.Models;
using TestWebAPI.ViewModels;

namespace TestWebAPI.Services
{
    public interface IKhachHangService

    {

        Task <KhachHang> addKhachHang(KhachHangViewModel khachHangViewModel);
        Task<KhachHang> Update(KhachHangViewModel khachHang);
        Task<IEnumerable<KhachHang>> GetAll();

    }
}

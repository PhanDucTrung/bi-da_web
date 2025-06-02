using TestWebAPI.Models;
using TestWebAPI.Repository.IBaseRepository;

namespace TestWebAPI.Repository
{
    public interface IKhachHangRepository: IBaseRepository<KhachHang>
    {
        Task<KhachHang?> GetKHbyCondition(string condition);
    }
}

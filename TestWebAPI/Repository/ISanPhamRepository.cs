using TestWebAPI.Models;
using TestWebAPI.Repository.IBaseRepository;
using TestWebAPI.ViewModels;

namespace TestWebAPI.Repository
{
    public interface ISanPhamRepository : IBaseRepository<SanPham>
    {
        Task<IEnumerable<SanPhamViewModel?>> GetALLSanPhamAsync();
        Task<IEnumerable<SanPhamViewModel?>> GetALLSanPhamNotOutofStock();
        //Task addSanPham(SanPhamViewModel sanPhamViewModel);\
        Task<SanPham?> GetSanPhamByName(SanPhamViewModel sanPhamViewModel);


    }

}

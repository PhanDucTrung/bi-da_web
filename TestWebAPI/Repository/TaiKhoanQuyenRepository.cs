using TestWebAPI.Models;
using TestWebAPI.Repository.IBaseRepository;

namespace TestWebAPI.Repository
{
    public class TaiKhoanQuyenRepository : BaseRepository<TaiKhoanQuyen>, ITaiKhoanQuyenRepository
    {
        public TaiKhoanQuyenRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}

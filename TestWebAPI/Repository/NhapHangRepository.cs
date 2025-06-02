using TestWebAPI.Models;
using TestWebAPI.Repository.IBaseRepository;

namespace TestWebAPI.Repository
{
    public class NhapHangRepository : BaseRepository<NhapHang>, INhapHangRepository
    {
        public NhapHangRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}

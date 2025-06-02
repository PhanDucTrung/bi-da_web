using Microsoft.EntityFrameworkCore;
using TestWebAPI.Models;

using TestWebAPI.Repository.IBaseRepository;

namespace TestWebAPI.Repository
{
    public class KhachHangRepository : BaseRepository<KhachHang>, IKhachHangRepository
    {

        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;
        public KhachHangRepository(ApplicationDbContext context, IConfiguration config) : base(context)
        {
            _context = context;
            _config = config;
        }

        public async Task<KhachHang?> GetKHbyCondition(string condition)
        {
           return await _context.KhachHang.FirstOrDefaultAsync(kh => kh.Email == condition
                                                                    ||kh.SoDienThoai==condition
                                                                    ||kh.HoTen==condition);
        }
    }
}

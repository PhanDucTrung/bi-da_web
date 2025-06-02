using Microsoft.EntityFrameworkCore;
using TestWebAPI.Models;
using TestWebAPI.Repository.IBaseRepository;

namespace TestWebAPI.Repository
{
    public class ChiTietHoaDonRepository : BaseRepository<ChiTietHoaDon>, IChiTietHoaDonRepository
    {

        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;
        public ChiTietHoaDonRepository(ApplicationDbContext context, IConfiguration config) : base(context)
        {
            _context = context;
            _config = config;
        }

        public async Task<ChiTietHoaDon?> GetCTHoaDonById(int MaSP, int MaHD)
        {
            return await _context.ChiTietHoaDon.FirstOrDefaultAsync(s => s.MaSanPham == MaSP && s.MaHoaDon==MaHD);
        }
    }
}

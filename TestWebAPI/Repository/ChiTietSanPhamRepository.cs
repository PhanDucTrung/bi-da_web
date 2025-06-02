using Microsoft.EntityFrameworkCore;
using TestWebAPI.Models;
using TestWebAPI.Repository.IBaseRepository;
using TestWebAPI.ViewModels;

namespace TestWebAPI.Repository
{
    public class ChiTietSanPhamRepository :BaseRepository<ChiTietSanPham>, IChiTietSanPhamRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;
        public ChiTietSanPhamRepository(ApplicationDbContext context, IConfiguration config) : base(context)
        {
            _context = context;
            _config = config;
        }

        public async Task<ChiTietSanPham?> GetCTSanPhamByIdSP(int MaSP)
        {
            return await _context.ChiTietSanPham.FirstOrDefaultAsync(s => s.MaSanPham == MaSP);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using TestWebAPI.Models;
using TestWebAPI.Repository.IBaseRepository;
using TestWebAPI.ViewModels;

namespace TestWebAPI.Repository
{
    public class BanRepository : BaseRepository<Ban>, IBanRepository
    {
        private readonly ApplicationDbContext _context;
        public BanRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BanViewModel?>> GetAllIforban()
        {
            return await (from Ban in _context.Ban
                          join LoaiBan in _context.LoaiBan on Ban.MaLoaiBan equals LoaiBan.MaLoaiBan
                          select new BanViewModel
                          {
                              MaBan = Ban.MaBan,
                              TenBan = Ban.TenBan,
                              TenLoaiBan = LoaiBan.TenLoaiBan,
                              MaLoaiBan = LoaiBan.MaLoaiBan,
                              TinhTrang = Ban.TinhTrang,
                              GioBatDauChoi = Ban.GioBatDauChoi,
                              GioKetThuc = Ban.GioKetThuc,
                              MaHoaDon = Ban.MaHoaDon,
                              MieuTa = LoaiBan.MieuTa,
                              GiaTheoGio = LoaiBan.GiaTheoGio,
                              DuongDanHinhAnh = LoaiBan.DuongDanHinhAnh
                          }).ToListAsync();
        }
        public async Task<Ban?> Gettbbyname(string? name)
        {
            return await _context.Ban.FirstOrDefaultAsync(a => a.TenBan == name);
        }
    }
}

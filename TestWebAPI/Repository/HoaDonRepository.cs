using Microsoft.EntityFrameworkCore;
using TestWebAPI.Models;
using TestWebAPI.Repository.IBaseRepository;
using TestWebAPI.ViewModels;

namespace TestWebAPI.Repository
{
    public class HoaDonRepository : BaseRepository<HoaDon>, IHoaDonRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;
        public HoaDonRepository(ApplicationDbContext context, IConfiguration config) : base(context)
        {
            _context = context;
            _config = config;
        }

        public async Task<IEnumerable<HoaDonViewModel?>> GetAllBill()
        {


            return await (from hd in _context.HoaDon
                          join tk in _context.TaiKhoan on hd.TaiKhoanThanhToan equals tk.MaTaiKhoan
                          join ban in _context.Ban on hd.MaBan equals ban.MaBan
                          join lb in _context.LoaiBan on ban.MaLoaiBan equals lb.MaLoaiBan
                          select new HoaDonViewModel
                          {
                              MaHoaDon = hd.MaHoaDon,
                              MaBan = hd.MaBan,
                              MaKhachHang = hd.MaKhachHang,
                              NgayLap = hd.NgayLap,
                              TenBan = ban.TenBan,
                              SoGioChoi = hd.SoGioChoi,
                              TenKhachHang = hd.TenKhachHang,
                              TaiKhoanThanhToan = hd.TaiKhoanThanhToan,
                              HoTen = tk.HoTen,
                              ThanhTien = hd.ThanhTien,
                              HinhThucThanhToan = hd.HinhThucThanhToan,
                              GiaTheoGio =lb.GiaTheoGio,
                              })

                                 .ToListAsync();

        }

        public async Task<ShowHoaDonViewModel?> Gethd(int maHoaDon)
        {
            return await _context.HoaDon
        .Where(hd => hd.MaHoaDon == maHoaDon)
        .Select(hd => new ShowHoaDonViewModel
        {
            MaHoaDon = hd.MaHoaDon,
            MaBan = hd.MaBan,
            NgayLap = hd.NgayLap,
            TenBan = hd.TenBan,
            cTHDViewModels = hd.ChiTietHoaDons!.Select(ct => new CTHDViewModel
            {
                MaChiTietHoaDon = ct.MaChiTietHoaDon,
                MaHoaDon = ct.MaHoaDon,
                MaSanPham = ct.MaSanPham,
                TenSanPham = ct.SanPham!.TenSanPham,  
                SoLuong = ct.SoLuong,
                GiaBan = ct.GiaBan
            }).ToList()
        })
        .FirstOrDefaultAsync();

         
        }


        public async Task<HoaDon?> GetHoaDonWithDetailsAsync(int maHoaDon)
        {
         return  await _context.HoaDon
      .Where(hd => hd.MaHoaDon == maHoaDon)
      .Select(hd => new HoaDon
      {
          MaHoaDon = hd.MaHoaDon,
          MaBan = hd.MaBan,
          NgayLap = hd.NgayLap,
          TenBan = hd.TenBan,
          SoGioChoi = hd.SoGioChoi,
          ThanhTien = hd.ThanhTien,
          MaKhachHang=hd.MaKhachHang,
          TenKhachHang=hd.TenKhachHang,
          HinhThucThanhToan=hd.HinhThucThanhToan,
          TaiKhoanThanhToan=hd.TaiKhoanThanhToan,
          
          cthd = hd.ChiTietHoaDons!.Select(ct => new CTHDViewModel
          {
              MaChiTietHoaDon = ct.MaChiTietHoaDon,
              MaHoaDon = ct.MaHoaDon,
              MaSanPham = ct.MaSanPham,
              TenSanPham = ct.SanPham!.TenSanPham,  // Lấy tên sản phẩm từ bảng SanPham
              SoLuong = ct.SoLuong,
              GiaBan = ct.GiaBan
          }).ToList()
      })
      .FirstOrDefaultAsync();

          
        }

    }
}

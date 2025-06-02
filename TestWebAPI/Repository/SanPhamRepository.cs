using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using TestWebAPI.Models;
using TestWebAPI.Repository.IBaseRepository;
using TestWebAPI.ViewModels;

namespace TestWebAPI.Repository
{
    public class SanPhamRepository : BaseRepository<SanPham>, ISanPhamRepository
    {

        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;

        public SanPhamRepository(ApplicationDbContext context, IConfiguration config) : base(context)
        {
            _context = context;
            _config = config;
        }

        public async Task<IEnumerable<SanPhamViewModel?>> GetALLSanPhamAsync()
        {

            return await(from sp in _context.SanPham
                        join ctsp in _context.ChiTietSanPham on sp.MaSanPham equals ctsp.MaSanPham
                        select new SanPhamViewModel
                        {
                             MaSanPham = sp.MaSanPham,
                             TenSanPham= sp.TenSanPham,
                             Gia =sp.Gia,
                             LoaiSanPham =sp.LoaiSanPham,
                             pathImg = sp.pathImg ,
                             GhiChu =sp.GhiChu,
                             DonViTinh = ctsp.DonViTinh,
                             SoLuongTon = ctsp.SoLuongTon ,
                             HanSuDung =ctsp.HanSuDung,
                             NguonNhap =ctsp.NguonNhap,
                             ChiTietLienLac=ctsp.ChiTietLienLac,
                             GiaNhap=ctsp.GiaNhap
                             })
                         
                             .ToListAsync();

        }

        public async Task<IEnumerable<SanPhamViewModel?>> GetALLSanPhamNotOutofStock()
        {
            return await(from sp in _context.SanPham
                         join ctsp in _context.ChiTietSanPham on sp.MaSanPham equals ctsp.MaSanPham
                         where ctsp.SoLuongTon > 0
                         select new SanPhamViewModel
                         {
                             MaSanPham = sp.MaSanPham,
                             TenSanPham = sp.TenSanPham,
                             Gia = sp.Gia,
                             LoaiSanPham = sp.LoaiSanPham,
                             pathImg = sp.pathImg,
                             DonViTinh = ctsp.DonViTinh,
                             SoLuongTon = ctsp.SoLuongTon,
                             HanSuDung = ctsp.HanSuDung
                         })

                          .ToListAsync();
        }

        public async Task<SanPham?> GetSanPhamByName(SanPhamViewModel sanPhamViewModel)
        {
            return await _context.SanPham.FirstOrDefaultAsync(s => s.TenSanPham == sanPhamViewModel.TenSanPham);
        }
        //public SanPhamRepository(ApplicationDbContext context) 
        //{
        //}

    }
}

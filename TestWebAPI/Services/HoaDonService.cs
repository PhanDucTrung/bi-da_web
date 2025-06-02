using System.Threading.Tasks.Dataflow;
using TestWebAPI.Models;
using TestWebAPI.Repository;
using TestWebAPI.ViewModels;

namespace TestWebAPI.Services
{
    public class HoaDonService : IHoaDonService
    {

        private readonly IHoaDonRepository _hoaDonRepository;
        private readonly IChiTietHoaDonRepository _chiTietHoaDonRepository;
        private readonly IBanRepository _banRepository;
        private readonly IChiTietSanPhamRepository _chiTietSanPhamRepository;


        public HoaDonService(IHoaDonRepository hoaDonRepository
                             ,IChiTietHoaDonRepository chiTietHoaDonRepository
                             ,IBanRepository banRepository
                             ,IChiTietSanPhamRepository chiTietSanPhamRepository)
        {
            _hoaDonRepository = hoaDonRepository;
            _chiTietHoaDonRepository = chiTietHoaDonRepository;
            _banRepository = banRepository;
            _chiTietSanPhamRepository=chiTietSanPhamRepository;
        }


        public async Task<string> addHoaDon(int maban)
        {
          
            var Ban = await _banRepository.GetByIdAsync(maban);
            if (Ban != null)
            {
                HoaDon hoaDon = new HoaDon()
                {
                    MaBan = Ban.MaBan,
                    TenBan = Ban.TenBan,
                    NgayLap = DateTime.Now,
                    TaiKhoanThanhToan=1,
                    MaKhachHang=1,
                };
                var hoadonmoi = await _hoaDonRepository.AddAsync(hoaDon);
                if (hoadonmoi != null)
                {
                    Ban.TinhTrang = "Đang sử dụng";
                    Ban.MaHoaDon = hoadonmoi.MaHoaDon;
                    Ban.GioBatDauChoi = DateTime.Now;
                    await _banRepository.UpdateAsync(Ban);
                }
                else { return "Lỗi Tạo Hóa Đơn"; }
            }
            else { return "không thấy bàn này"; }


                return "Book Bàn Thành Công";

        }

        public async Task<string> AddandUpdateCTHD(CTHDViewModel cTHDViewModel)
        {
          
           
            var checkhd=await _chiTietHoaDonRepository.GetCTHoaDonById(cTHDViewModel.MaSanPham, cTHDViewModel.MaHoaDon);
            if (checkhd== null)
            {
                ChiTietHoaDon cthd = new ChiTietHoaDon()
                {
                    MaHoaDon = cTHDViewModel.MaHoaDon,  
                    MaSanPham = cTHDViewModel.MaSanPham,
                    SoLuong = cTHDViewModel.SoLuong,
                    GiaBan = cTHDViewModel.GiaBan*cTHDViewModel.SoLuong,
                };
             await _chiTietHoaDonRepository.AddAsync(cthd);
            }
            else
            {   
                if (checkhd.SoLuong==1 && cTHDViewModel.SoLuong==-1 )
                {
                    await _chiTietHoaDonRepository.DeleteAsync(checkhd);
                }
                else
                {
                    checkhd.SoLuong += cTHDViewModel.SoLuong;
                    checkhd.GiaBan = cTHDViewModel.GiaBan * checkhd.SoLuong;
                    await _chiTietHoaDonRepository.UpdateAsync(checkhd);
                }
               
            }
            var checkctsp = await _chiTietSanPhamRepository.GetByIdAsync(cTHDViewModel.MaSanPham);
            if (checkctsp != null)
            {
                checkctsp.SoLuongTon -=  cTHDViewModel.SoLuong;
                await _chiTietSanPhamRepository.UpdateAsync(checkctsp);
            }
            else return "có lỗi xảy ra";

            return "Thành Công";
        }

        public async Task<HoaDon?> ThanhToan(HoaDonViewModel hoaDonViewModel, int id)
        {

          var hoadon =  await _hoaDonRepository.GetByIdAsync(hoaDonViewModel.MaHoaDon);
            if (hoadon != null)
            {
                hoadon.SoGioChoi = hoaDonViewModel.SoGioChoi;
                hoadon.ThanhTien = hoaDonViewModel.ThanhTien;
                hoadon.MaKhachHang = hoaDonViewModel.MaKhachHang;
                hoadon.TenKhachHang = hoaDonViewModel.TenKhachHang;
                hoadon.HinhThucThanhToan = hoaDonViewModel.HinhThucThanhToan;
                hoadon.TaiKhoanThanhToan = id;
                await _hoaDonRepository.UpdateAsync(hoadon);
            }
          
            var Ban = await _banRepository.GetByIdAsync(hoaDonViewModel.MaBan);
            if (Ban!=null)
            {
                Ban.MaHoaDon = 0;
                Ban.TinhTrang = "Trống";
                Ban.GioBatDauChoi=null;

                await _banRepository.UpdateAsync(Ban);
            }

            return await _hoaDonRepository.GetHoaDonWithDetailsAsync(hoaDonViewModel.MaHoaDon);
        }

        public async Task<HoaDon?> GetHoaDonWithDetailsAsync(int maHoaDon)
        {
          return await _hoaDonRepository.GetHoaDonWithDetailsAsync(maHoaDon);   
        }

        public async Task<ShowHoaDonViewModel?> gethd(int maHoaDon)
        {
          return await _hoaDonRepository.Gethd(maHoaDon);

        }

        public async Task<IEnumerable<HoaDonViewModel?>> GetAllBill()
        {
           return await _hoaDonRepository.GetAllBill();
        }
    }
}

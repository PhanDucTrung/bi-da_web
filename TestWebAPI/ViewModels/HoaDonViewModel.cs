using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace TestWebAPI.ViewModels
{
    public class HoaDonViewModel
    {

        public int MaHoaDon { get; set; }
        public int MaBan { get; set; }
        public string? TenBan { get; set; }
        public DateTime? NgayLap { get; set; }
        public decimal? GiaTheoGio { get; set; }
        public decimal? SoGioChoi { get; set; }
        public decimal? ThanhTien { get; set; }
        public int MaKhachHang { get; set; }
        public string? TenKhachHang { get; set; }
        public string? HinhThucThanhToan { get; set; }
        public int TaiKhoanThanhToan { get; set; }
        public string? HoTen { get; set; }

    }
}

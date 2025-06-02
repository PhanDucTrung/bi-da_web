using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using TestWebAPI.ViewModels;

namespace TestWebAPI.Models
{
    public class HoaDon
    {
        [Key]
        [Required]
        public int MaHoaDon { get; set; }

       
 
        [ForeignKey("Ban")]
        public int MaBan { get; set; }

        public DateTime? NgayLap { get; set; }

        
        public string? TenBan { get; set; }
        public decimal? SoGioChoi { get; set; }
        public decimal? ThanhTien { get; set; }


        [ForeignKey("KhachHang")]
        public int MaKhachHang { get; set; }
        public string? TenKhachHang { get;  set; }
        public string? HinhThucThanhToan { get;  set; }


        [ForeignKey("TaiKhoan")]
        public int TaiKhoanThanhToan { get; set; }

        [JsonIgnore]
        public Account? TaiKhoan { get; set; }
        [JsonIgnore]
        public Ban? Ban { get; set; }
        [JsonIgnore]
        public KhachHang? KhachHang { get; set; }

        public ICollection<ChiTietHoaDon>? ChiTietHoaDons { get; set; }
        public ICollection<CTHDViewModel>? cthd { get; set; }

    }
}

using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TestWebAPI.Models;

namespace TestWebAPI.ViewModels
{
    public class CTHDViewModel
    {
        [Key]
        public int MaChiTietHoaDon { get; set; }
        public int MaHoaDon { get; set; }
        public string? TenSanPham { get; set; }  
        public int MaSanPham { get; set; }
        public int? SoLuong { get; set; }
        public int? SoLuongTon { get; set; }
        public decimal? GiaBan { get; set; }

       
    }
}

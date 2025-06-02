using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace TestWebAPI.Models
{
    public class ChiTietSanPham
    {
        [Key]
        [Required]
        public int MaChiTietSanPham { get; set; }

   
        [ForeignKey("SanPham")]
        public int MaSanPham { get; set; }

        public string? DonViTinh { get; set; }  
    
        public string? GhiChu { get; set; }
        public int? SoLuongTon { get; set; }
        public DateOnly? HanSuDung { get; set; }

        public decimal? GiaNhap { get; set; }
        public string? NguonNhap { get; set; }
        public string? ChiTietLienLac { get; set; }
        public DateOnly? NgayNhap { get; set; }

        //public SanPham  SanPham { get; set; }   

    }
}

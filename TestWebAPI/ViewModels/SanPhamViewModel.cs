using System.ComponentModel.DataAnnotations;

namespace TestWebAPI.ViewModels
{
    public class SanPhamViewModel
    {

  
        public int? MaSanPham { get; set; }

        [Required]
        [StringLength(255)]
        public string? TenSanPham { get; set; }

        public decimal? Gia { get; set; }

        public string? GhiChu { get; set; }
        public string? LoaiSanPham { get; set; }

        public string? pathImg { get; set; }

        public string? DonViTinh { get; set; }

        public decimal? GiaNhap { get; set; }
        public int? SoLuongNhap { get; set; }

        public string? NguonNhap  { get; set; }

        public string? ChiTietLienLac { get; set; }

        public DateOnly? NgayNhap { get; set; }

        public int? SoLuongTon { get; set; }
        public DateOnly? HanSuDung { get; set; }


    }
}

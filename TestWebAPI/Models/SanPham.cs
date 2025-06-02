using System.ComponentModel.DataAnnotations;

namespace TestWebAPI.Models
{
    public class SanPham
    {
        [Key]
        [Required]
        public int MaSanPham { get; set; }

        [Required]
        [StringLength(255)]  
        public string? TenSanPham { get; set; }

        public decimal? Gia {  get; set; }

        [Required]
        [StringLength(50)]
        public string? LoaiSanPham { get; set; }


        [StringLength(255)]
        public string? GhiChu { get; set; }

   
        [StringLength(255)]
        public string? pathImg { get; set; }


        public ICollection<ChiTietHoaDon>? ChiTietHoaDons { get; set; }
        //public ICollection<ChiTietSanPham>? ChiTietSanPhams { get; set; }
        public ICollection<NhapHang>? NhapHangs { get; set; }



    }
}

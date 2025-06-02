using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace TestWebAPI.Models
{
    public class NhapHang
    {
        [Key]
        [Required]
        public int MaNhapHang { get; set; }

     
        [ForeignKey("SanPham")]
        public int MaSanPham { get; set; }

        public int? SoLuongNhap { get; set; }

        public DateOnly? NgayNhapHang { get; set; }

        public decimal? GiaNhap { get; set; }

        [JsonIgnore]
        public SanPham? SanPham { get; set; }


    }
}

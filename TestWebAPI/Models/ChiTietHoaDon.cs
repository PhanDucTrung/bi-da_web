using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace TestWebAPI.Models
{
    public class ChiTietHoaDon
    {

        [Key]
        [Required]
        public int MaChiTietHoaDon { get; set; }

        
        [ForeignKey("HoaDon")]
        public int MaHoaDon { get; set; }

       
        [ForeignKey("SanPham")]
        public int MaSanPham { get; set; }

        public int? SoLuong {  get; set; }  

        public decimal? GiaBan { get; set; }

        [JsonIgnore]
        public HoaDon?  HoaDon { get; set; }
        [JsonIgnore]
        public SanPham? SanPham { get; set; }    

    }
}

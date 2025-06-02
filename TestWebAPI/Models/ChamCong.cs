using Microsoft.AspNetCore.Connections;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace TestWebAPI.Models
{
    public class ChamCong
    {

        [Key]
        [Required]
        public int MaChamCong { get; set; }

      
        [ForeignKey("TaiKhoan")]
        public int MaNhanVien { get; set; }

        public DateTime? GioBatDau { get; set; }

        public DateTime? GioKetThuc { get; set; }


        public decimal? SoTienBanDau { get; set; }

  
        public decimal? SoTienDuTinh { get; set; }

      
        public decimal? SoTienThucTe { get; set; }

    
        public decimal? ThoiGianLamViec { get; set; }

        [JsonIgnore]
        public Account? TaiKhoan { get; set; }
    }
}

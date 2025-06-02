using System.ComponentModel.DataAnnotations;

namespace TestWebAPI.Models
{
    public class KhachHang
    {

        [Key]
        [Required]
        public int MaKhachHang { get; set; }

        [Required]
        [StringLength(255)]
        public string? HoTen { get; set; }

        [StringLength(15)]
        public string? SoDienThoai { get; set; }

        [StringLength(255)]
        public string? Email { get; set; }

        public int ? SoDiemTichLuy { get; set; }

        public ICollection<HoaDon>? HoaDons { get; set; }

    }
}

using System.ComponentModel.DataAnnotations;

namespace TestWebAPI.ViewModels
{
    public class RegisterViewModel
    {

        [Required]
        [StringLength(255)]
        public string ? HoTen { get; set; } 


        public string? ChucVu { get; set; } 
        public string?  LoaiNhanVien { get; set; } 
        public string? DiaChi { get; set; } 
        public string? SoDienThoai { get; set; } 
        public DateTime? NgaySinh { get; set; }
        public DateTime? NgayVaoLam { get; set; }

        [Required]
        [StringLength(255)]
        public string? TaiKhoan { get; set; } 

        [Required]
        [StringLength(255)]
        public string? MatKhau { get; set; }
        public string ?PathImg { get; set; } 
    }
}

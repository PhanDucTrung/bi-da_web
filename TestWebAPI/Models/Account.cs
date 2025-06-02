
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;

namespace TestWebAPI.Models
{
    public class Account
    {
        [Key]
        [Required]
        public int MaTaiKhoan { get; set; }

        [Required]
        [StringLength(255)]
        public string? HoTen { get; set; } 

        [Required]
        [StringLength(255)]
        public string? ChucVu { get; set; } 

        [Required]
        [StringLength(255)]
        public string? LoaiNhanVien { get; set; } 

        [StringLength(255)]
        public string ?DiaChi { get; set; } 

        [StringLength(15)]
        public string? SoDienThoai { get; set; } 

        public DateTime? NgaySinh { get; set; }

        public DateTime? NgayVaoLam { get; set; }

        [Required]
        [StringLength(255)]
        public string ?  TaiKhoan { get; set; } 

        [Required]
        [StringLength(255)]
        public string? MatKhau { get; set; } 

        [StringLength(255)]
        public string  ?PathImg { get; set; }


        //public ICollection<TaiKhoanQuyen>? TaiKhoanQuyens { get; set; }
        public ICollection<ChamCong>? ChamCongs { get; set; }
        public ICollection<HoaDon>? HoaDons { get; set; }
    }
}

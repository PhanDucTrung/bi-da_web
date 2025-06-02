using System.ComponentModel.DataAnnotations;

namespace TestWebAPI.ViewModels
{
    public class LoginViewModel
    {
        [Required]
        [StringLength(255)]
        public string? TaiKhoan { get; set; }

        [Required]
        [StringLength(255)]
        public string? MatKhau { get; set; }
    }
}

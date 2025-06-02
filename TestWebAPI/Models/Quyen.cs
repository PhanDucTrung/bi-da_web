using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;

namespace TestWebAPI.Models
{
    public class Quyen
    {
        [Key]
        [Required]
        public int MaQuyen { get; set; }

        [Required]
        [StringLength(255)]
        public string? TenQuyen { get; set; }

      //Navigation
      public ICollection<TaiKhoanQuyen>? TaiKhoanQuyens { get; set; }
    }   
}

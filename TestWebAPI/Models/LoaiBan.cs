using System.ComponentModel.DataAnnotations;

namespace TestWebAPI.Models
{
    public class LoaiBan
    {

        [Key]
        [Required]
        public int MaLoaiBan { get; set; }

       [Required]
       [StringLength(255)]
       public string? TenLoaiBan { get; set; }
        
        public decimal? GiaTheoGio {  get; set; }

        [StringLength(255)]
        public string? MieuTa { get; set; }

        [StringLength(255)]
        public string? DuongDanHinhAnh { get; set; }
        ICollection<Ban>? Bans { get; set; }

    }
}

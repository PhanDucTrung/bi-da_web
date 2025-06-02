using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace TestWebAPI.Models
{
    public class Ban
    {

        [Key]
        [Required]
        public int MaBan { get; set; }


        [Required]
        [StringLength(50)]
        public string? TenBan { get; set; }

       
        [ForeignKey("LoaiBan")]
        public int MaLoaiBan { get; set; }

        [Required]
        [StringLength(50)]
        public string? TinhTrang { get; set; }
       
        public DateTime? GioBatDauChoi { get; set; }
        public DateTime? GioKetThuc { get; set; }

        public int? MaHoaDon {  get; set; }

        [JsonIgnore]
        public LoaiBan? LoaiBan { get; set; }

        public ICollection<HoaDon>? HoaDones { get; set; }
    




    }
}

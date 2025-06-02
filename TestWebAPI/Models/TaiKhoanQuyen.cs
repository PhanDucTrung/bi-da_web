using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace TestWebAPI.Models
{
    public class TaiKhoanQuyen
    {

        
        [ForeignKey("TaiKhoan")]
        public int MaTaiKhoan { get; set; }

        [Key]
        [ForeignKey("Quyen")]
        public int MaQuyen { get; set; }


        //public Account? TaiKhoan { get; set; }
        [JsonIgnore]
        public Quyen? Quyen { get; set; }
    }
}

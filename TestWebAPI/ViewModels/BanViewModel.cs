using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace TestWebAPI.ViewModels
{
    public class BanViewModel
    {

    
        public int MaBan { get; set; }

        public string? TenBan { get; set; }

        public int MaLoaiBan { get; set; }

        public string? TinhTrang { get; set; }

        public DateTime? GioBatDauChoi { get; set; }
        public DateTime? GioKetThuc { get; set; }

        public int? MaHoaDon { get; set; }

        public string? TenLoaiBan { get; set; }

        public decimal? GiaTheoGio { get; set; }


        public string? MieuTa { get; set; }

        public string? DuongDanHinhAnh { get; set; }
        public IFormFile? Image { get; set; }
    }
}

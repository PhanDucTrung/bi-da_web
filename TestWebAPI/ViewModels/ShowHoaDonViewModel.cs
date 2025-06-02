using TestWebAPI.Models;

namespace TestWebAPI.ViewModels
{
    public class ShowHoaDonViewModel
    {

        public int MaHoaDon { get; set; }
        public int MaBan { get; set; }
        public DateTime? NgayLap { get; set; }
        public string? TenBan { get; set; }
        //public int MaChiTietHoaDon { get; set; }

        public ICollection<CTHDViewModel>? cTHDViewModels { get; set; }


    }
}

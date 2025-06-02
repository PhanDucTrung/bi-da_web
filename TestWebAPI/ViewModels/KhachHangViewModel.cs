using System.ComponentModel.DataAnnotations;

namespace TestWebAPI.ViewModels
{
    public class KhachHangViewModel
    {

      
        public string? HoTen { get; set; }

        public string? SoDienThoai { get; set; }

        public string? Email { get; set; }

        public int? SoDiemTichLuy { get; set; }

    }
}

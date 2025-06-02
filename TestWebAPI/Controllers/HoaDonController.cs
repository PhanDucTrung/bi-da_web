using Microsoft.AspNetCore.Mvc;
using TestWebAPI.Fillters;
using TestWebAPI.Models;
using TestWebAPI.Services;
using TestWebAPI.ViewModels;


namespace TestWebAPI.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class HoaDonController:ControllerBase
    {

        private readonly IHoaDonService _hoaDonService;

        public HoaDonController(IHoaDonService hoaDonService)
        {
            _hoaDonService = hoaDonService;
        }

        [HttpGet("GetHoaDonWithDetails/{maHoaDon}")]
      
        public async Task<IActionResult> GetHoaDonWithDetails(int maHoaDon)
        {
            var hoaDon = await _hoaDonService.GetHoaDonWithDetailsAsync(maHoaDon);

            if (hoaDon == null)
            {
                return NotFound(new { message = "Không tìm thấy hóa đơn" });
            }

            return Ok(hoaDon);
        }


        [HttpGet("Gethd/{maHoaDon}")]

        public async Task<IActionResult> Gethd(int maHoaDon)
        {
            var hoaDon = await _hoaDonService.gethd(maHoaDon);

            if (hoaDon == null)
            {
                return NotFound(new { message = "Không tìm thấy hóa đơn" });
            }
            return Ok(hoaDon);
        }

        [HttpGet("GetAllBil")]

        public async Task<IActionResult> GetAllBil()
        {
            var hoaDon = await _hoaDonService.GetAllBill();

            if (hoaDon == null)
            {
                return NotFound(new { message = "Không tìm thấy hóa đơn" });
            }
            return Ok(hoaDon);
        }

        [HttpPost("thanhtoan")]
        [ServiceFilter(typeof(JwtAuthorizationAttribute))] 
        public async Task<IActionResult> thanhtoan(HoaDonViewModel view)
        {   
         
            if (HttpContext.Items.TryGetValue("MaTaiKhoan", out var maTaiKhoan) && maTaiKhoan != null)
            {
                if (int.TryParse(maTaiKhoan.ToString(), out int MaTaiKhoan))
                {
                    var bill = await _hoaDonService.ThanhToan(view, MaTaiKhoan);

                    if (bill == null)
                    {
                        return NotFound(new { message = "Không tìm thấy bill" });
                    }
                    return Ok(bill);
                }
            }
            return Unauthorized("đăng nhập trc");
        }

        [HttpPost("addbill")]
  
        public async Task<IActionResult> addbill([FromBody] HoaDonViewModel data)
        {
            var result = await _hoaDonService.addHoaDon(data.MaBan);
            return Ok(result);
        }



        [HttpPost("additem")]
        public async Task<IActionResult> additem([FromBody] CTHDViewModel data)
        {
            var result = await _hoaDonService.AddandUpdateCTHD(data);
            return Ok(result);
        }


    }
}

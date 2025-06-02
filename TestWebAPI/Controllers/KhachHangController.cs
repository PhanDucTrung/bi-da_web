using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using TestWebAPI.Models;
using TestWebAPI.Services;
using TestWebAPI.ViewModels;

namespace TestWebAPI.Controllers
{


    [ApiController]
    [Route("api/[controller]")]
    public class KhachHangController :ControllerBase
    {
        private readonly IKhachHangService _khachHangService;

        public KhachHangController(IKhachHangService khachHangService)
        {
            _khachHangService = khachHangService;
        }



        [HttpGet("All")]
        //https:localhost:port/api/KhachHang/All

        public async Task<IActionResult> GetAllKhachHang()
        {
            var khachHang = await _khachHangService.GetAll();
            if (khachHang == null)
            {
                return NotFound();
            }
            return Ok(khachHang);
        }


        [HttpPost("updatekh")]
        //https:localhost:port/api/KhachHang/updatekh
        public async Task<IActionResult> update([FromBody] KhachHangViewModel khachHang)
        {
          
            try
            {
                var result = await _khachHangService.Update(khachHang);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {

                return BadRequest(new { Message = ex.Message });
            }
         
        }


        [HttpPost("add")]
        //https:localhost:port/api/KhachHang/add
        public async Task<IActionResult> addSanPham([FromBody] KhachHangViewModel view)
        {
       

            try
            {
                var result = await _khachHangService.addKhachHang(view);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {

                return BadRequest(new { Message = ex.Message });
            }



        }
    }
}

using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TestWebAPI.Models;
using TestWebAPI.Services;
using TestWebAPI.ViewModels;


namespace TestWebAPI.Controllers
{


    [ApiController]
    [Route("api/[controller]")]
    public class SanPhamController: ControllerBase
    {
        private readonly ISanPhamService _sanPhamService;
        public SanPhamController(ISanPhamService sanPhamService)
        {
            _sanPhamService = sanPhamService;
        }

        [HttpGet("All")]
        //https:localhost:port/api/SanPham/All

        public async Task<IActionResult> GetAllSanPham()
        {
            var sanpham = await _sanPhamService.GetALLSanPhamAsync();
            if (sanpham == null)
            {
                return NotFound();
            }
            return Ok(sanpham);
        }

        [HttpGet("Notoutofstock")]
        //https:localhost:port/api/SanPham/Notoutofstock
        public async Task<IActionResult> GetAllSanPhamNotOutofStock()
        {
            var sanpham = await _sanPhamService.GetALLSanPhamNotOutofStock();
            if (sanpham == null)
            {
                return NotFound();
            }
            return Ok(sanpham);
        }

        [HttpPost("update")]
        //https:localhost:port/api/SanPham/up
        public async Task<IActionResult> update( SanPham sanPham)
        {
            await _sanPhamService.Update(sanPham);

            return Ok("thanh cong");
        }


        [HttpPost("add")]
        //https:localhost:port/api/SanPham/add
        public async Task<IActionResult> addSanPham(SanPhamViewModel view)
        {
         var result=   await _sanPhamService.addSanPham(view);
            return Ok(result);       
        }

    }
}

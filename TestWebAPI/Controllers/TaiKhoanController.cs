using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Threading.Tasks;
using TestWebAPI.Fillters;
using TestWebAPI.Models;
using TestWebAPI.Services;
using TestWebAPI.ViewModels;



namespace TestWebAPI.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class TaiKhoanController : ControllerBase
    {
        private readonly ITaiKhoanService _taiKhoanService;
        
       

        public TaiKhoanController(ITaiKhoanService taiKhoanService)
        {
            _taiKhoanService = taiKhoanService;
         
        }
        //https:localhost:port/api/TaiKhoan/register    
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterViewModel registerViewModel)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var createdTaiKhoan = await _taiKhoanService.RegisterAsync(registerViewModel);
                return Ok(createdTaiKhoan);
            }
            catch (ArgumentException ex)
            {

                return BadRequest(new { Message = ex.Message});
            }
        
          
        }
        //https:localhost:port/api/TaiKhoan/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody]LoginViewModel loginViewModel)
        {
            try
            {
                var check = await _taiKhoanService.CheckLoginAsync(loginViewModel);
                return Ok(new { check });
            }
            catch (ArgumentException ex)
            {

                return BadRequest(new { Message = ex.Message });
            }

        }

        [HttpGet("AnotherAction")]
        [ServiceFilter(typeof(JwtAuthorizationAttribute))] // Áp dụng bộ lọc cho action khác
        public IActionResult AnotherAction()
        {
            if (HttpContext.Items.TryGetValue("MaTaiKhoan", out var maTaiKhoan))
            {
                return Ok($"Chào mừng người dùng có mã tài khoản: {maTaiKhoan}");
            }

            return Unauthorized("Không tìm thấy mã tài khoản.");
        }


        [HttpGet("All")]
        //https:localhost:port/api/TaiKhoan/All
        public async Task<IActionResult> GetAllTaiKhoan()
        {
            var taiKhoan = await _taiKhoanService.GetALLTaiKhoanAsync();
            if (taiKhoan == null)
            {
                return NotFound();
            }
            return Ok(taiKhoan);
        }

        //https:localhost:port/api/TaiKhoan/delete     
        [HttpPost("delete")]
        public async Task<IActionResult> delete(RegisterViewModel registerViewModel)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var delete = await _taiKhoanService.Delete(registerViewModel);
                return Ok(new {message = "thanhcong"});
            }
            catch (ArgumentException ex)
            {

                return BadRequest(new { Message = ex.Message });
            }


        }
    }

}

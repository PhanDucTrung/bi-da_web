using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using TestWebAPI.Models;
using TestWebAPI.Services;
using TestWebAPI.ViewModels;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TestWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BanController: ControllerBase
    {
        private readonly IBanService _banService;

        public BanController(IBanService banService)
        {
            _banService = banService;
        }


        [HttpGet("GetALLBan")]
        //https:localhost:port/api/Ban/GetALLBan
        public async Task<IActionResult> GetAllBan()
        {
            var banViewModels = await _banService.GetAllIforban();
            if (banViewModels == null)
            {
                return NotFound();
            }
            return Ok(banViewModels);
        }


        [HttpGet("GetALLLoaiBan")]
  
        public async Task<IActionResult> GetALLLoaiBan()
        {
            var banViewModels = await _banService.GetAllLoaiBan();
            if (banViewModels == null)
            {
                return NotFound();
            }
            return Ok(banViewModels);
        }



        [HttpPost("addBan")]
        //https:localhost:port/api/Ban/addBan
        public async Task<IActionResult> ban([FromBody] BanViewModel view)
        {
          
            try
            {
                var result = await _banService.addBan(view);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {

                return BadRequest(new { Message = ex.Message });
            }
        }


        [HttpPost("addLoaiBan")]
        //https:localhost:port/api/Ban/addBan
        public async Task<IActionResult> addLoaiBan([FromForm] BanViewModel model)
        {
           
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var addkind = await _banService.addLoaiBan(model);
                return Ok(addkind);
            }
            catch (ArgumentException ex)
            {

                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpPut("updateLoaiBan")]
        public async Task<IActionResult> UpdateLoaiBan([FromForm] BanViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var updatekind = await _banService.UpdateLoaiBan(model);
                return Ok(updatekind);
            }
            catch (ArgumentException ex)
            {

                return BadRequest(new { Message = ex.Message });
            }

        }


        [HttpPost("updateban")]
        public async Task<IActionResult> updateban([FromBody] BanViewModel data)
        {
            try
            {
                var result = await _banService.UpdateBan(data);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {

                return BadRequest(new { Message = ex.Message });
            }
          
        }

    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;



namespace TestWebAPI.Fillters
{
   
        public class JwtAuthorizationAttribute : Attribute, IAuthorizationFilter
        {
        
            private readonly IConfiguration _config;

            public JwtAuthorizationAttribute(IConfiguration config)
            {
                _config = config;
               
            }

            public void OnAuthorization(AuthorizationFilterContext context)
            {
                var authorizationHeader = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault();

                if (authorizationHeader == null || !authorizationHeader.StartsWith("Bearer "))
                {
                    context.Result = new UnauthorizedResult();
                    return;
                }

                var token = authorizationHeader.Substring("Bearer".Length).Trim();
                var key = Encoding.ASCII.GetBytes(_config["Jwt:Key"]??"");
                var issuer = _config["Jwt:Issuer"];
                var audience = _config["Jwt:Audience"];
                var handler = new JwtSecurityTokenHandler();
                 try
                 {
                    var validationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = issuer,
                        ValidAudience = audience,
                        IssuerSigningKey = new SymmetricSecurityKey(key)
                    };

                    var principal = handler.ValidateToken(token, validationParameters, out var securityToken);
                     // Lấy claim MaTaiKhoan
                    var maTaiKhoanClaim = principal.Claims.FirstOrDefault(claim => claim.Type == ClaimTypes.NameIdentifier);
                    if (maTaiKhoanClaim == null)
                   {
                    context.Result = new UnauthorizedResult();
                    return;
                     }
                   var maTaiKhoan = maTaiKhoanClaim.Value;

                   // Lưu trữ MaTaiKhoan trong HttpContext để sử dụng sau này
                     context.HttpContext.Items["MaTaiKhoan"] = maTaiKhoan;
                 }

                 catch
                {
                    context.Result = new UnauthorizedResult();
                }
            }
        }
    }


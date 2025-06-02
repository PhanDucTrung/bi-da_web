
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using TestWebAPI.Models;
using TestWebAPI.ViewModels;
namespace TestWebAPI.Repository
{

    public class TaiKhoanRepository : ITaiKhoanRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;

        public TaiKhoanRepository(ApplicationDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public async Task<Account> AddTaiKhoanAsync(RegisterViewModel registerViewModel)
        {
            var account = new Account
            {
                HoTen = registerViewModel.HoTen,
                ChucVu = registerViewModel.ChucVu,
                LoaiNhanVien = registerViewModel.LoaiNhanVien,
                DiaChi = registerViewModel.DiaChi,
                SoDienThoai = registerViewModel.SoDienThoai,
                NgaySinh = registerViewModel.NgaySinh,
                NgayVaoLam = registerViewModel.NgayVaoLam,
                TaiKhoan = registerViewModel.TaiKhoan,
                MatKhau = registerViewModel.MatKhau,
                PathImg = registerViewModel.PathImg
            };
            _context.TaiKhoan.Add(account);
            await _context.SaveChangesAsync();
            return account;
        }
        public async Task<bool> Delete(RegisterViewModel registerViewModel)
        {
            var taiKhoan = await _context.TaiKhoan.FirstOrDefaultAsync(a => a.TaiKhoan == registerViewModel.TaiKhoan);
            if (taiKhoan == null)
            {
                return false;
            }

            _context.TaiKhoan.Remove(taiKhoan);
            await _context.SaveChangesAsync();
            return true;
        }


        public async Task<IEnumerable<Account?> >GetALLTaiKhoanAsync()
        {
            return await _context.TaiKhoan.ToListAsync();
        }

        public async Task<Account?> GetTaiKhoanByIdAsync(int maTaiKhoan)
        {
            return await _context.TaiKhoan.FindAsync(maTaiKhoan);
        }
       

        public async Task<Account?> GetTaiKhoanByNameAsync(RegisterViewModel registerViewModel)
        {
            return await _context.TaiKhoan.FirstOrDefaultAsync( a => a.TaiKhoan == registerViewModel.TaiKhoan );
        }


        public async Task<string> CheckLoginAsync(LoginViewModel loginViewModel)
        {
           Account? account= await _context.TaiKhoan
            .FirstOrDefaultAsync(a => a.TaiKhoan == loginViewModel.TaiKhoan
                                   && a.MatKhau == loginViewModel.MatKhau);
            if (account != null)
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(_config["Jwt:Key"] ?? "");
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new[] {
                new Claim(ClaimTypes.NameIdentifier, account.MaTaiKhoan.ToString()),
                //new Claim(ClaimTypes.Name, account.TaiKhoan)
            }),
                    Expires = DateTime.UtcNow.AddDays(30),
                    Issuer = _config["Jwt:Issuer"],
                    Audience = _config["Jwt:Audience"],
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };
                var token = tokenHandler.CreateToken(tokenDescriptor);
                var jwttoken= tokenHandler.WriteToken(token);
                return jwttoken;
            }
            else 
            {
                throw new Exception("sai thông tin");
            }
          

            
        }
    }
}

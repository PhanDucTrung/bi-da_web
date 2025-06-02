using TestWebAPI.Models;
using TestWebAPI.ViewModels;

namespace TestWebAPI.Services
{
    public interface ITaiKhoanService
    {

        Task<Account> RegisterAsync(RegisterViewModel registerViewModel);

        //Task<Account?> GetTaiKhoanByIdAsync(int maTaiKhoan);
        Task<IEnumerable<Account?>> GetALLTaiKhoanAsync();
        Task<Account?> GetTaiKhoanByNameAsync(RegisterViewModel registerViewModel);
        Task<bool> Delete(RegisterViewModel registerViewModel);
        Task<string> CheckLoginAsync(LoginViewModel loginViewModel);

    }
}

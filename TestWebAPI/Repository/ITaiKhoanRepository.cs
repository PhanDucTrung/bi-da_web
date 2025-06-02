using TestWebAPI.Models;
using System;
using TestWebAPI.ViewModels;

namespace TestWebAPI.Repository
{
  
        public interface ITaiKhoanRepository
        {
        Task<Account> AddTaiKhoanAsync(RegisterViewModel registerViewModel);
        Task<Account?>  GetTaiKhoanByIdAsync(int maTaiKhoan); 
        Task<Account?>  GetTaiKhoanByNameAsync(RegisterViewModel registerViewModel);
        Task<string>  CheckLoginAsync(LoginViewModel loginViewModel);
        Task<bool> Delete(RegisterViewModel registerViewModel);

        Task<IEnumerable<Account?>> GetALLTaiKhoanAsync();

    }

}

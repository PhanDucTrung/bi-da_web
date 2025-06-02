using TestWebAPI.Models;
using TestWebAPI.Repository;
using TestWebAPI.ViewModels;

namespace TestWebAPI.Services
{
    public class TaiKhoanService : ITaiKhoanService
    {
        private readonly ITaiKhoanRepository _taiKhoanRepository;

        public TaiKhoanService(ITaiKhoanRepository taiKhoanRepository)
        {
            _taiKhoanRepository = taiKhoanRepository;
        }
      
        public async Task<Account> RegisterAsync(RegisterViewModel registerViewModel) 
        {
            var checkName = await _taiKhoanRepository.GetTaiKhoanByNameAsync(registerViewModel);
            if (checkName != null)
            {
                throw new ArgumentException("đã có tk này");
            }

            return await _taiKhoanRepository.AddTaiKhoanAsync(registerViewModel);
        }
        public async Task<Account?> GetTaiKhoanByIdAsync(int maTaiKhoan)
        {
            return await _taiKhoanRepository.GetTaiKhoanByIdAsync(maTaiKhoan);
        }
        public async Task<bool> Delete (RegisterViewModel registerViewModel)
        {
            return await _taiKhoanRepository.Delete(registerViewModel);
        }

        public async Task<Account?> GetTaiKhoanByNameAsync(RegisterViewModel registerViewModel)
        {
            return await _taiKhoanRepository.GetTaiKhoanByNameAsync(registerViewModel);
        }
        public async Task<IEnumerable<Account?>> GetALLTaiKhoanAsync()
        {
            return await _taiKhoanRepository.GetALLTaiKhoanAsync();
        }

        public async Task<string> CheckLoginAsync(LoginViewModel loginViewModel)
        {
            return await _taiKhoanRepository.CheckLoginAsync(loginViewModel);
        }
    }
}

using TestWebAPI.Models;
using TestWebAPI.Repository;
using TestWebAPI.ViewModels;

namespace TestWebAPI.Services
{
    public class KhachHangService : IKhachHangService
    {

        private readonly IKhachHangRepository _khachHangRepository;
    

        public KhachHangService(IKhachHangRepository khachHangRepository)
        {
            _khachHangRepository = khachHangRepository;
           
        }

        public async Task <KhachHang> addKhachHang(KhachHangViewModel khachHangViewModel)
        {
            
          var check =  await _khachHangRepository.GetKHbyCondition(khachHangViewModel.Email ?? "");
            if (check!=null)
            {
                throw new ArgumentException("đã có kh này r");
            }

            KhachHang khachHang = new KhachHang()
            {
                HoTen = khachHangViewModel.HoTen,
                Email = khachHangViewModel.Email,
                SoDienThoai = khachHangViewModel.SoDienThoai,
                SoDiemTichLuy = 0

            };
             await _khachHangRepository.AddAsync(khachHang);

            return khachHang;


        }

        public async Task<IEnumerable<KhachHang>> GetAll()
        {
         return await _khachHangRepository.GetAllAsync();
        }

        public async Task<KhachHang> Update(KhachHangViewModel khachHang)
        {
            var check = await _khachHangRepository.GetKHbyCondition(khachHang.HoTen??"");
            if (check != null)
            {
                check.HoTen = khachHang.HoTen;
                check.SoDienThoai=khachHang.SoDienThoai;
                check.Email = khachHang.Email;
                await _khachHangRepository.UpdateAsync(check);
                return check;
            }
            else
            {
                throw new ArgumentException("không tìm thấy kh");
            }

       
        }
    }
}

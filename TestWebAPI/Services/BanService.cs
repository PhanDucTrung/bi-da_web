using Microsoft.EntityFrameworkCore;
using TestWebAPI.Models;
using TestWebAPI.Repository;
using TestWebAPI.ViewModels;

namespace TestWebAPI.Services
{
    public class BanService : IBanService
    {
        private readonly IBanRepository _banRepository;
        private readonly ILoaiBanRepository _LoaibanRepository;

        public BanService(IBanRepository banRepository, ILoaiBanRepository loaibanRepository)
        {
            _banRepository = banRepository;
            _LoaibanRepository = loaibanRepository;
        }

        public async Task<Ban?> addBan(BanViewModel ban)
        {
            var check = await _banRepository.Gettbbyname(ban.TenBan);
            if (check != null)
            {
              
                throw new ArgumentException("đã có bàn này r");
            }
            Ban newtb = new Ban()
            {
                TenBan = ban.TenBan,
                MaLoaiBan = ban.MaLoaiBan,
                MaHoaDon = 0,
                TinhTrang = "Trống",
                GioBatDauChoi =null,
                GioKetThuc=null,
            };
            await _banRepository.AddAsync(newtb);
            return newtb;

        }
        public async Task<IEnumerable<LoaiBan?>> addLoaiBan(BanViewModel banViewModel)
        {
          var loaiban=  await _LoaibanRepository.Getkindtbbyname(banViewModel.TenLoaiBan);
            if (loaiban != null)
            {
                throw new ArgumentException("có loại bàn này r");
            }
            LoaiBan newlb = new LoaiBan()
            {
                TenLoaiBan = banViewModel.TenLoaiBan,
                GiaTheoGio = banViewModel.GiaTheoGio,
                MieuTa = banViewModel.MieuTa
            };
            // Nếu có file ảnh, xử lý lưu file
            if (banViewModel.Image != null && banViewModel.Image.Length > 0)
            {
                // Tạo thư mục lưu ảnh nếu chưa tồn tại
                var uploadDirectory = Path.Combine(Directory.GetCurrentDirectory(), "WEB", "img", "BanBillar");
                if (!Directory.Exists(uploadDirectory))
                {
                    Directory.CreateDirectory(uploadDirectory);
                }

                // Đặt tên file duy nhất (có thể dùng Guid hoặc id)
                var fileName = banViewModel.Image.FileName;
                var filePath = Path.Combine(uploadDirectory, fileName);
                if (!System.IO.File.Exists(filePath))
                {
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await banViewModel.Image.CopyToAsync(stream);
                    }
                }
                // Cập nhật đường dẫn file vào LoaiBan
                newlb.DuongDanHinhAnh = $"\\img\\BanBillar\\{fileName}";
            }
            await _LoaibanRepository.AddAsync(newlb);
            return await _LoaibanRepository.GetAllAsync();
        }

        public  async Task<IEnumerable<BanViewModel?>> GetAllIforban()
        {
            return await _banRepository.GetAllIforban();
        }

        public async Task<IEnumerable<LoaiBan?>> GetAllLoaiBan()
        {
          return  await _LoaibanRepository.GetAllAsync();
        }

        public async Task<Ban?> UpdateBan(BanViewModel ban)
        {
            var check = await _banRepository.GetByIdAsync(ban.MaBan);
            if (check != null)
            {
                check.TenBan = ban.TenBan;
                check.MaLoaiBan = ban.MaLoaiBan;
                await _banRepository.UpdateAsync(check);
                return check;
            }
            else { throw new ArgumentException("ko thấy bàn này "); }


         
        }

        public async Task<IEnumerable<LoaiBan?>> UpdateLoaiBan(BanViewModel banViewModel)
        {
            // Tìm LoaiBan theo id
            var loaiBan = await _LoaibanRepository.GetByIdAsync(banViewModel.MaLoaiBan);
            if (loaiBan == null)
            {
                throw new ArgumentException("ko thấy loại bàn này");
            }

            // Cập nhật các thông tin khác
            loaiBan.TenLoaiBan = banViewModel.TenLoaiBan;
            loaiBan.GiaTheoGio = banViewModel.GiaTheoGio;
            loaiBan.MieuTa = banViewModel.MieuTa;

            // Nếu có file ảnh, xử lý lưu file
            if (banViewModel.Image != null && banViewModel.Image.Length > 0)
            {
                // Tạo thư mục lưu ảnh nếu chưa tồn tại
                var uploadDirectory = Path.Combine(Directory.GetCurrentDirectory(), "WEB", "img", "BanBillar");
                if (!Directory.Exists(uploadDirectory))
                {
                    Directory.CreateDirectory(uploadDirectory);
                }

                // Đặt tên file duy nhất (có thể dùng Guid hoặc id)
                var fileName =banViewModel.Image.FileName;
                var filePath = Path.Combine(uploadDirectory, fileName);
                if (!System.IO.File.Exists(filePath))
                {
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await banViewModel.Image.CopyToAsync(stream);
                    }
                }
                // Cập nhật đường dẫn file vào LoaiBan
                loaiBan.DuongDanHinhAnh = $"\\img\\BanBillar\\{fileName}";
            }

                // Lưu thay đổi vào database
                  await _LoaibanRepository.UpdateAsync(loaiBan);
                    return await _LoaibanRepository.GetAllAsync();
         
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using TestWebAPI.Models;
using TestWebAPI.Repository;
using TestWebAPI.ViewModels;

namespace TestWebAPI.Services
{
    public class SanPhamService : ISanPhamService
    {
        private readonly ISanPhamRepository _sanPhamRepository;
        private readonly IChiTietSanPhamRepository _chiTietSanPhamRepository;
        private readonly INhapHangRepository _nhapHangRepository;

        public SanPhamService(ISanPhamRepository sanPhamRepository,
                              IChiTietSanPhamRepository chiTietSanPhamRepository,
                              INhapHangRepository nhapHangRepository)
        {
            _sanPhamRepository = sanPhamRepository;
            _chiTietSanPhamRepository = chiTietSanPhamRepository;
            _nhapHangRepository =nhapHangRepository;
        }

        public async Task<string> addSanPham(SanPhamViewModel sanPhamViewModel)
        {
            string result = "";
            int maSp;
            ChiTietSanPham chiTietSanPham = new ChiTietSanPham()
            {
              
                GiaNhap = sanPhamViewModel.GiaNhap,
                GhiChu = sanPhamViewModel.GhiChu,
                NguonNhap = sanPhamViewModel.NguonNhap,
                ChiTietLienLac = sanPhamViewModel.ChiTietLienLac,
                NgayNhap = sanPhamViewModel.NgayNhap,
                HanSuDung = sanPhamViewModel.HanSuDung,
                DonViTinh = sanPhamViewModel.DonViTinh,

            };
            var check = await _sanPhamRepository.GetSanPhamByName(sanPhamViewModel);
            if (check == null)
            {
                SanPham Sanpham = new SanPham()
                {
                    TenSanPham = sanPhamViewModel.TenSanPham,
                    Gia = sanPhamViewModel.Gia,
                    GhiChu = sanPhamViewModel.GhiChu,
                    LoaiSanPham = sanPhamViewModel.LoaiSanPham,
                    pathImg = sanPhamViewModel.pathImg,
                    
                    
                };


                await _sanPhamRepository.AddAsync(Sanpham);
                 maSp = Sanpham.MaSanPham;
                chiTietSanPham.MaSanPham= maSp;

                chiTietSanPham.SoLuongTon = sanPhamViewModel.SoLuongNhap;
               
             
                await _chiTietSanPhamRepository.AddAsync(chiTietSanPham);

                result = "Thêm mới Sản Phẩm và";
            }
            else
            {
                maSp = check.MaSanPham;
                

                var ctsp = await _chiTietSanPhamRepository.GetCTSanPhamByIdSP(maSp);
                if (ctsp==null)
                {
                    return "lỗi";
                }
                ctsp.SoLuongTon += sanPhamViewModel.SoLuongNhap;
                
                    await   _chiTietSanPhamRepository.UpdateAsync(ctsp);
              
            }
            NhapHang nhapHang = new NhapHang()
            {
                MaSanPham = maSp,
                SoLuongNhap=sanPhamViewModel.SoLuongNhap,
                NgayNhapHang=sanPhamViewModel.NgayNhap,
                GiaNhap=sanPhamViewModel.GiaNhap,
            };

                await _nhapHangRepository.AddAsync(nhapHang);



            return result + " Nhập Thêm Sản Phẩm Thành Công";
        }

        public  async Task<IEnumerable<SanPhamViewModel?>> GetALLSanPhamAsync()
        {
            return await _sanPhamRepository.GetALLSanPhamAsync();
        }


        public async Task<IEnumerable<SanPhamViewModel?>> GetALLSanPhamNotOutofStock()
        {
            return await _sanPhamRepository.GetALLSanPhamNotOutofStock();
        }

        /// <summary>
        /// Truyền vào id sản phẩm để tìm ra sản phẩm cần sửa
        /// Code dòng 31: sửa các trường cần sửa, rồi lưu lại
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task Update(SanPham sanpham)
        {
                await _sanPhamRepository.UpdateAsync(sanpham);
           
        }
    }
}

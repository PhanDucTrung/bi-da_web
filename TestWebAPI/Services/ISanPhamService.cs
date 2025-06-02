using TestWebAPI.Models;
using System;
using TestWebAPI.ViewModels;

namespace TestWebAPI.Services
{
    public interface ISanPhamService
    {
        Task<IEnumerable<SanPhamViewModel?>> GetALLSanPhamAsync();
        Task<IEnumerable<SanPhamViewModel?>> GetALLSanPhamNotOutofStock();

        public Task Update( SanPham sanpham);
        public Task<string> addSanPham( SanPhamViewModel sanPhamViewModel);
    }
}

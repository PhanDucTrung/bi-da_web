using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using TestWebAPI.ViewModels;



namespace TestWebAPI.Models
{
    
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {   

        }

        public DbSet<Account> TaiKhoan { get; set; }
        public DbSet<Ban> Ban { get; set; }
        public DbSet<LoaiBan> LoaiBan { get; set; }
        public DbSet<HoaDon> HoaDon { get; set; }
        public DbSet<ChamCong> ChamCong { get; set; }
        public DbSet<Quyen> Quyen { get; set; }
        public DbSet<TaiKhoanQuyen> TaiKhoanQuyen { get; set; }
        public DbSet<ChiTietHoaDon> ChiTietHoaDon { get; set; }
        public DbSet<ChiTietSanPham> ChiTietSanPham { get; set; }
        public DbSet<SanPham> SanPham { get; set; }
        public DbSet<NhapHang> NhapHang { get; set; }
        public DbSet<KhachHang> KhachHang { get; set; }
        //public DbSet<ShowHoaDonViewModel> showHoaDons { get; set; }
        //public DbSet<CTHDViewModel> CTHDViewModels { get; set; }


        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);
        //    modelBuilder.Entity<TaiKhoanQuyen>()
        //        .HasKey(w => new { w.Quyen, w.MaQuyen });
        //}
    }

}

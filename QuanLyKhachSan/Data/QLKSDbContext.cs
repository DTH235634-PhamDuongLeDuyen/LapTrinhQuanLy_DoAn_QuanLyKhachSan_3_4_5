using Microsoft.EntityFrameworkCore;
using System.Configuration;

namespace QuanLyKhachSan.Data
{
    public class QLKSDbContext : DbContext
    {
        public DbSet<KhachHang> KhachHang { get; set; }
        public DbSet<NhanVien> NhanVien { get; set; }
        public DbSet<Phong> Phong { get; set; }
        public DbSet<DichVu> DichVu { get; set; }
        public DbSet<DatPhong> DatPhong { get; set; }
        public DbSet<DatDichVu> DatDichVu { get; set; }
        public DbSet<HoaDon> HoaDon { get; set; }
        public DbSet<HoaDon_ChiTiet> HoaDon_ChiTiet { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    ConfigurationManager.ConnectionStrings["QLKSConnection"].ConnectionString);
            }
        }
    }
}
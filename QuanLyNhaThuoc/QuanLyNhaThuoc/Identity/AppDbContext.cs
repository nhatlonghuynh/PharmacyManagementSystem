using Microsoft.AspNet.Identity.EntityFramework;
using QuanLyNhaThuoc.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Cryptography.X509Certificates;
using System.Web;

namespace QuanLyNhaThuoc.Identity
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext() : base("QuanLyNhaThuoc") { }
        public DbSet<Products> SanPham { get; set; }
        public DbSet<Brands> NhaCungCap { get; set; }
        public DbSet<Categories> DanhMuc { get; set; }
        public DbSet<Promotion> KhuyenMai { get; set; }
        public DbSet<Order> HoaDon { get; set; }
        public DbSet<OrderDetail> ChiTietHoaDon { get; set; }
        public DbSet<WarehouseReceipt> PhieuNhap { get; set; }
        public DbSet<WarehouseReceiptDetail> ChiTietPhieuNhap { get; set; }
        public DbSet<Inventory> TonKho { get; set; }
        public DbSet<Price> GiaBan { get; set; }
        public DbSet<Coupon> PhieuGiamGia { get; set; }
        public DbSet<CouponManager> QuanLyPhieuGiamGia { get; set; }
        public DbSet<RedemptionPoints> DiemThuong { get; set; }
        public DbSet<RedemptionPointsManager> LichSuDoiThuong { get; set; }
        public DbSet<ItemReward> QuaThuong { get; set; }
        protected override void OnModelCreating(System.Data.Entity.DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Áp dụng lớp cấu hình 1:1 đã sửa
            modelBuilder.Configurations.Add(new RedemptionPointsConfiguration());

            // ... Các cấu hình 1:n khác giữ nguyên ...
            modelBuilder.Entity<RedemptionPointsManager>()
                .HasRequired(p => p.User)
                .WithMany(u => u.LichSuDoiThuong)
                .HasForeignKey(p => p.UserId)
                .WillCascadeOnDelete(false);

            // Quản lý Phiếu Giảm Giá đã phát hành (1:n)
            modelBuilder.Entity<CouponManager>()
                .HasRequired(c => c.User) // Phiếu giảm giá yêu cầu một User
                .WithMany(u => u.PhieuGiamGiaDaNhan) // User có nhiều phiếu giảm giá
                .HasForeignKey(c => c.MaKhachHang) // Dùng MaKH làm khóa ngoại
                .WillCascadeOnDelete(false); // Nên thêm để ngăn xóa User làm mất toàn bộ phiếu

            modelBuilder.Entity<Prescription>()
                .HasRequired(o => o.User)
                .WithMany(u => u.ToaThuoc)
                .HasForeignKey(o => o.MaKH)
                .WillCascadeOnDelete(false);
        }
    }
}
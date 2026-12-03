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
        public DbSet<Position> ChucVu { get; set; }
        public DbSet<Employee> NhanVien { get; set; }
        public DbSet<Customer> KhachHang { get; set; }
        public DbSet<ItemReward> QuaThuong { get; set; }
        public DbSet<Prescription> ToaThuoc { get; set; }
        public DbSet<PrescriptionDetails> ChiTietToaThuoc { get; set; }
        public DbSet<PromotionDetails> ChiTietKhuyenMai { get; set; }
        public DbSet<CategoryStyles> LoaiDanhMuc { get; set; }
        public DbSet<PurchaseRequest> PhieuDeXuat { get; set; }
        public DbSet<PurchaseRequestDetail> ChiTietPhieuDeXuat { get; set; }
        public DbSet<RewardHistory> LichSuDoiThuong { get; set; }
        public DbSet<UserAddress> DiaChiKhachHang { get; set; }
        protected override void OnModelCreating(System.Data.Entity.DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =========================================================================
            // 1. CẤU HÌNH LIÊN KẾT TÀI KHOẢN (IDENTITY)
            // =========================================================================

            // Cấu hình Nhân Viên liên kết với Account (Có thể null nếu chưa cấp nick)
            modelBuilder.Entity<Employee>()
                .HasOptional(e => e.Account)
                .WithMany()
                .HasForeignKey(e => e.AccountId);

            // Cấu hình Khách Hàng liên kết với Account (Khách vãng lai thì null)
            modelBuilder.Entity<Customer>()
                .HasOptional(c => c.Account)
                .WithMany()
                .HasForeignKey(c => c.AccountId);

            // =========================================================================
            // 2. CẤU HÌNH NGHIỆP VỤ (SỬA LẠI THEO BẢNG MỚI)
            // =========================================================================

            // Quản lý Phiếu Giảm Giá (CouponManager) -> Liên kết với CUSTOMER
            modelBuilder.Entity<CouponManager>()
                .HasRequired(c => c.Customer)         // Sửa: Yêu cầu một Customer thực
                .WithMany(k => k.PhieuGiamGias)       // Sửa: Customer có danh sách phiếu
                .HasForeignKey(c => c.MaKhachHang)    // Khóa ngoại trỏ về Customer.MaKH (int)
                .WillCascadeOnDelete(false);

            // Toa Thuốc (Prescription) -> Liên kết với CUSTOMER
            modelBuilder.Entity<Prescription>()
                .HasRequired(p => p.Customer)         // Sửa: Yêu cầu một Customer
                .WithMany(k => k.ToaThuocs)           // Sửa: Customer có danh sách toa
                .HasForeignKey(p => p.MaKH)           // Khóa ngoại trỏ về Customer.MaKH (int)
                .WillCascadeOnDelete(false);

            // Hóa Đơn (Order) -> Liên kết với CUSTOMER (Bổ sung thêm cho chặt chẽ)
            modelBuilder.Entity<Order>()
                .HasOptional(o => o.Customer)         // Có thể null nếu muốn (hoặc Required tùy bạn)
                .WithMany(k => k.HoaDons)
                .HasForeignKey(o => o.MaKH)
                .WillCascadeOnDelete(false);          // Xóa khách không mất lịch sử hóa đơn

            // Hóa Đơn (Order) -> Liên kết với EMPLOYEE (Người lập đơn)
            modelBuilder.Entity<Order>()
                .HasOptional(o => o.Employee)
                .WithMany(e => e.HoaDons)
                .HasForeignKey(o => o.MaNV)
                .WillCascadeOnDelete(false);

            // =========================================================================
            // 3. CÁC CẤU HÌNH KHÁC (GIỮ NGUYÊN)
            // =========================================================================

            // Phiếu Đề Xuất (PurchaseRequest) -> Giữ nguyên
            modelBuilder.Entity<PurchaseRequest>()
                .HasRequired(p => p.NhaCungCap)       // Bắt buộc có NCC
                .WithMany()                           // NCC không cần list phiếu (hoặc thêm nếu muốn)
                .HasForeignKey(p => p.maNCC)
                .WillCascadeOnDelete(false);

            // Phiếu Nhập (WarehouseReceipt) -> Liên kết Nhân viên lập phiếu
            modelBuilder.Entity<WarehouseReceipt>()
                .HasRequired(w => w.NhanVienLap)
                .WithMany(e => e.PhieuNhaps)
                .HasForeignKey(w => w.MaNV_Lap)
                .WillCascadeOnDelete(false);

            // 1. Bảng User (Tài khoản) -> Đổi thành "TaiKhoan"
            modelBuilder.Entity<AppUser>().ToTable("TaiKhoan");

            // 2. Bảng Role (Quyền) -> Đổi thành "VaiTro"
            modelBuilder.Entity<IdentityRole>().ToTable("VaiTro");

            // 3. Bảng liên kết User-Role (Nhiều-Nhiều) -> Đổi thành "PhanQuyen"
            modelBuilder.Entity<IdentityUserRole>().ToTable("PhanQuyen");

            // 4. Bảng Claims (Lưu thông tin phụ của user) -> Đổi thành "TaiKhoan_Claims"
            modelBuilder.Entity<IdentityUserClaim>().ToTable("TaiKhoan_Claims");

            // 5. Bảng Logins (Lưu liên kết Facebook/Google...) -> Đổi thành "TaiKhoan_Logins"
            modelBuilder.Entity<IdentityUserLogin>().ToTable("TaiKhoan_Logins");

            // =========================================================================
            // CÁC CẤU HÌNH NGHIỆP VỤ KHÁC (GIỮ NGUYÊN CODE CŨ CỦA BẠN DƯỚI ĐÂY)
            // =========================================================================
            // Đổi Id -> MaTaiKhoan
            modelBuilder.Entity<AppUser>().Property(p => p.Id).HasColumnName("MaTaiKhoan");

            // Đổi UserName -> TenDangNhap
            modelBuilder.Entity<AppUser>().Property(p => p.UserName).HasColumnName("TenDangNhap");

            // Đổi Email -> ThuDienTu
            modelBuilder.Entity<AppUser>().Property(p => p.Email).HasColumnName("Email");

            // Đổi PasswordHash -> MatKhau (Đã mã hóa)
            modelBuilder.Entity<AppUser>().Property(p => p.PasswordHash).HasColumnName("MatKhau");

            // Đổi PhoneNumber -> SoDienThoai
            modelBuilder.Entity<AppUser>().Property(p => p.PhoneNumber).HasColumnName("SoDienThoai");

            // Đổi SecurityStamp -> ChuoiBaoMat (Dùng để check thay đổi thông tin)
            modelBuilder.Entity<AppUser>().Property(p => p.SecurityStamp).HasColumnName("ChuoiBaoMat");

            modelBuilder.Entity<AppUser>().Property(p => p.EmailConfirmed).HasColumnName("XacNhanEmail");
            modelBuilder.Entity<AppUser>().Property(p => p.PhoneNumberConfirmed).HasColumnName("XacNhanSoDienThoai");
            modelBuilder.Entity<AppUser>().Property(p => p.TwoFactorEnabled).HasColumnName("XacThuc2Lop");
            modelBuilder.Entity<AppUser>().Property(p => p.LockoutEndDateUtc).HasColumnName("ThoiGianKetThucKhoaTaiKhoan");
            modelBuilder.Entity<AppUser>().Property(p => p.LockoutEnabled).HasColumnName("KhoaTuDong");
            modelBuilder.Entity<AppUser>().Property(p => p.AccessFailedCount).HasColumnName("SoLanDangNhapSai");







            // =========================================================================
            // 3. ĐỔI TÊN CỘT CHO BẢNG "VaiTro" (IdentityRole)
            // =========================================================================

            // Đổi Id -> MaVaiTro
            modelBuilder.Entity<IdentityRole>().Property(r => r.Id).HasColumnName("MaVaiTro");

            // Đổi Name -> TenVaiTro (Admin, Manager...)
            modelBuilder.Entity<IdentityRole>().Property(r => r.Name).HasColumnName("TenVaiTro");

            // =========================================================================
            // 4. CẤU HÌNH CÁC BẢNG KHÁC (Giữ nguyên)
            // =========================================================================

           
            // Cấu hình Nhân Viên - Tài Khoản
            modelBuilder.Entity<Employee>()
                .HasOptional(e => e.Account)
                .WithMany()
                .HasForeignKey(e => e.AccountId);


        }
    }
}
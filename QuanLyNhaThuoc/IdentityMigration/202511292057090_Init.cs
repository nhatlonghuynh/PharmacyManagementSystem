namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Init : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ChiTietHoaDon",
                c => new
                    {
                        MaHD = c.Int(nullable: false),
                        MaSP = c.Int(nullable: false),
                        SoLuong = c.Int(nullable: false),
                        DonGia = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => new { t.MaHD, t.MaSP })
                .ForeignKey("dbo.HoaDon", t => t.MaHD, cascadeDelete: true)
                .ForeignKey("dbo.SanPham", t => t.MaSP, cascadeDelete: true)
                .Index(t => t.MaHD)
                .Index(t => t.MaSP);
            
            CreateTable(
                "dbo.HoaDon",
                c => new
                    {
                        MaHD = c.Int(nullable: false, identity: true),
                        MaKH = c.Int(),
                        MaNV = c.Int(),
                        NgayDat = c.DateTime(nullable: false),
                        TongTien = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TrangThai = c.String(maxLength: 255),
                        GhiChu = c.String(),
                        AnhChuyenKhoang = c.String(),
                        TrangThaiThanhToan = c.String(),
                        NgayDuyet = c.DateTime(),
                        NgayNhanHang = c.DateTime(),
                        NguoiDuyet = c.String(),
                    })
                .PrimaryKey(t => t.MaHD)
                .ForeignKey("dbo.KhachHang", t => t.MaKH)
                .ForeignKey("dbo.NhanVien", t => t.MaNV)
                .Index(t => t.MaKH)
                .Index(t => t.MaNV);
            
            CreateTable(
                "dbo.KhachHang",
                c => new
                    {
                        MaKH = c.Int(nullable: false, identity: true),
                        HoTen = c.String(nullable: false),
                        SoDienThoai = c.String(),
                        DiaChi = c.String(),
                        NgaySinh = c.DateTime(),
                        GioiTinh = c.String(),
                        DiemTichLuy = c.Int(nullable: false),
                        CapDothanhVien = c.String(),
                        AccountId = c.String(maxLength: 128),
                    })
                .PrimaryKey(t => t.MaKH)
                .ForeignKey("dbo.AspNetUsers", t => t.AccountId)
                .Index(t => t.AccountId);
            
            CreateTable(
                "dbo.AspNetUsers",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        FullName = c.String(),
                        CreatedDate = c.DateTime(nullable: false),
                        Email = c.String(maxLength: 256),
                        EmailConfirmed = c.Boolean(nullable: false),
                        PasswordHash = c.String(),
                        SecurityStamp = c.String(),
                        PhoneNumber = c.String(),
                        PhoneNumberConfirmed = c.Boolean(nullable: false),
                        TwoFactorEnabled = c.Boolean(nullable: false),
                        LockoutEndDateUtc = c.DateTime(),
                        LockoutEnabled = c.Boolean(nullable: false),
                        AccessFailedCount = c.Int(nullable: false),
                        UserName = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.UserName, unique: true, name: "UserNameIndex");
            
            CreateTable(
                "dbo.AspNetUserClaims",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(nullable: false, maxLength: 128),
                        ClaimType = c.String(),
                        ClaimValue = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.AspNetUserLogins",
                c => new
                    {
                        LoginProvider = c.String(nullable: false, maxLength: 128),
                        ProviderKey = c.String(nullable: false, maxLength: 128),
                        UserId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.LoginProvider, t.ProviderKey, t.UserId })
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.AspNetUserRoles",
                c => new
                    {
                        UserId = c.String(nullable: false, maxLength: 128),
                        RoleId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.UserId, t.RoleId })
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .ForeignKey("dbo.AspNetRoles", t => t.RoleId, cascadeDelete: true)
                .Index(t => t.UserId)
                .Index(t => t.RoleId);
            
            CreateTable(
                "dbo.QuanLyPhieuGiamGia",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MaPhieuGiamGia = c.Int(nullable: false),
                        MaKhachHang = c.Int(nullable: false),
                        MaHD = c.Int(nullable: false),
                        NgayNhan = c.DateTime(nullable: false),
                        NgayHetHan = c.DateTime(nullable: false),
                        TrangThai = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.PhieuGiamGia", t => t.MaPhieuGiamGia, cascadeDelete: true)
                .ForeignKey("dbo.KhachHang", t => t.MaKhachHang)
                .ForeignKey("dbo.HoaDon", t => t.MaHD, cascadeDelete: true)
                .Index(t => t.MaPhieuGiamGia)
                .Index(t => t.MaKhachHang)
                .Index(t => t.MaHD);
            
            CreateTable(
                "dbo.PhieuGiamGia",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TenPhieu = c.String(),
                        GiaTriGiam = c.Decimal(nullable: false, precision: 18, scale: 2),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.ToaThuoc",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        MaKH = c.Int(nullable: false),
                        MaHD = c.Int(nullable: false),
                        Path = c.String(),
                        PathStyle = c.String(),
                        DoctorName = c.String(),
                        diagnosis = c.String(),
                    })
                .PrimaryKey(t => t.id)
                .ForeignKey("dbo.KhachHang", t => t.MaKH)
                .ForeignKey("dbo.HoaDon", t => t.MaHD, cascadeDelete: true)
                .Index(t => t.MaKH)
                .Index(t => t.MaHD);
            
            CreateTable(
                "dbo.NhanVien",
                c => new
                    {
                        MaNV = c.Int(nullable: false, identity: true),
                        HoTen = c.String(nullable: false),
                        NgaySinh = c.DateTime(nullable: false),
                        DiaChi = c.String(),
                        SDT = c.String(),
                        CCCD = c.String(),
                        MaChucVu = c.Int(nullable: false),
                        AccountId = c.String(maxLength: 128),
                    })
                .PrimaryKey(t => t.MaNV)
                .ForeignKey("dbo.AspNetUsers", t => t.AccountId)
                .ForeignKey("dbo.ChucVu", t => t.MaChucVu, cascadeDelete: true)
                .Index(t => t.MaChucVu)
                .Index(t => t.AccountId);
            
            CreateTable(
                "dbo.ChucVu",
                c => new
                    {
                        MaChucVu = c.Int(nullable: false, identity: true),
                        TenChucVu = c.String(nullable: false, maxLength: 50),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.MaChucVu);
            
            CreateTable(
                "dbo.PhieuNhap",
                c => new
                    {
                        MaPhieuNhap = c.Int(nullable: false, identity: true),
                        NgayLap = c.DateTime(nullable: false),
                        NgayDuyet = c.DateTime(),
                        NgayNhapHang = c.DateTime(nullable: false),
                        MaNV_Lap = c.Int(nullable: false),
                        NguoiLap = c.String(),
                        NguoiDuyet = c.String(),
                        TrangThai = c.String(),
                        GhiChu = c.String(),
                        MaPhieuDeXuat = c.Int(),
                    })
                .PrimaryKey(t => t.MaPhieuNhap)
                .ForeignKey("dbo.NhanVien", t => t.MaNV_Lap)
                .ForeignKey("dbo.PhieuDeXuat", t => t.MaPhieuDeXuat)
                .Index(t => t.MaNV_Lap)
                .Index(t => t.MaPhieuDeXuat);
            
            CreateTable(
                "dbo.ChiTietPhieuNhap",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MaPhieuNhap = c.Int(nullable: false),
                        maSP = c.Int(nullable: false),
                        SoLo = c.String(),
                        HanSD = c.DateTime(nullable: false),
                        SoLuong = c.Int(nullable: false),
                        GiaNhap = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ThanhTien = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.PhieuNhap", t => t.MaPhieuNhap, cascadeDelete: true)
                .ForeignKey("dbo.SanPham", t => t.maSP, cascadeDelete: true)
                .Index(t => t.MaPhieuNhap)
                .Index(t => t.maSP);
            
            CreateTable(
                "dbo.SanPham",
                c => new
                    {
                        maSP = c.Int(nullable: false, identity: true),
                        tenSP = c.String(nullable: false),
                        anh = c.String(),
                        CachSD = c.String(nullable: false),
                        donVi = c.String(nullable: false),
                        congDung = c.String(nullable: false),
                        thanhPhan = c.String(nullable: false),
                        maLoai = c.Int(nullable: false),
                        maNCC = c.Int(nullable: false),
                        TrangThai = c.String(),
                    })
                .PrimaryKey(t => t.maSP)
                .ForeignKey("dbo.NhaCungCap", t => t.maNCC, cascadeDelete: true)
                .ForeignKey("dbo.DanhMuc", t => t.maLoai, cascadeDelete: true)
                .Index(t => t.maLoai)
                .Index(t => t.maNCC);
            
            CreateTable(
                "dbo.NhaCungCap",
                c => new
                    {
                        maNCC = c.Int(nullable: false, identity: true),
                        tenNCC = c.String(nullable: false),
                        diaChi = c.String(nullable: false),
                        email = c.String(nullable: false),
                        QuocGia = c.String(),
                        SDT = c.String(),
                    })
                .PrimaryKey(t => t.maNCC);
            
            CreateTable(
                "dbo.DanhMuc",
                c => new
                    {
                        maLoai = c.Int(nullable: false, identity: true),
                        tenLoai = c.String(nullable: false),
                        MaLoaiDanhMuc = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.maLoai)
                .ForeignKey("dbo.LoaiDanhMuc", t => t.MaLoaiDanhMuc, cascadeDelete: true)
                .Index(t => t.MaLoaiDanhMuc);
            
            CreateTable(
                "dbo.LoaiDanhMuc",
                c => new
                    {
                        MaLoaiDanhMuc = c.Int(nullable: false, identity: true),
                        TenLoaiDanhMuc = c.String(),
                    })
                .PrimaryKey(t => t.MaLoaiDanhMuc);
            
            CreateTable(
                "dbo.PhieuDeXuat",
                c => new
                    {
                        MaPhieuDeXuat = c.Int(nullable: false, identity: true),
                        NgayLap = c.DateTime(nullable: false),
                        NguoiLap = c.String(),
                        maNCC = c.Int(nullable: false),
                        GhiChu = c.String(),
                        TrangThai = c.String(),
                        NgayDuyet = c.DateTime(),
                        NguoiDuyet = c.String(),
                        TongTienDuKien = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.MaPhieuDeXuat)
                .ForeignKey("dbo.NhaCungCap", t => t.maNCC)
                .Index(t => t.maNCC);
            
            CreateTable(
                "dbo.ChiTietPhieuDeXuat",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MaPhieuDeXuat = c.Int(nullable: false),
                        MaSP = c.Int(nullable: false),
                        SoLuongDeXuat = c.Int(nullable: false),
                        SoLuongDuyet = c.Int(nullable: false),
                        GiaDuKien = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ThanhTienDuKien = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.PhieuDeXuat", t => t.MaPhieuDeXuat, cascadeDelete: true)
                .ForeignKey("dbo.SanPham", t => t.MaSP, cascadeDelete: true)
                .Index(t => t.MaPhieuDeXuat)
                .Index(t => t.MaSP);
            
            CreateTable(
                "dbo.ChiTietKhuyenMai",
                c => new
                    {
                        MaChiTietKM = c.Int(nullable: false, identity: true),
                        MaKM = c.Int(nullable: false),
                        maSP = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.MaChiTietKM)
                .ForeignKey("dbo.KhuyenMai", t => t.MaKM, cascadeDelete: true)
                .ForeignKey("dbo.SanPham", t => t.maSP, cascadeDelete: true)
                .Index(t => t.MaKM)
                .Index(t => t.maSP);
            
            CreateTable(
                "dbo.KhuyenMai",
                c => new
                    {
                        MaKM = c.Int(nullable: false, identity: true),
                        TenKM = c.String(),
                        MoTa = c.String(),
                        PhanTramKM = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TienGiam = c.Decimal(nullable: false, precision: 18, scale: 2),
                        NgayBatDau = c.DateTime(nullable: false),
                        NgayKetThuc = c.DateTime(nullable: false),
                        TrangThai = c.Boolean(nullable: false),
                        NgayTao = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.MaKM);
            
            CreateTable(
                "dbo.ChiTietToaThuoc",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MaToa = c.Int(nullable: false),
                        MaSP = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ToaThuoc", t => t.MaToa, cascadeDelete: true)
                .ForeignKey("dbo.SanPham", t => t.MaSP, cascadeDelete: true)
                .Index(t => t.MaToa)
                .Index(t => t.MaSP);
            
            CreateTable(
                "dbo.GiaBan",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MaThuoc = c.Int(nullable: false),
                        GiaBan = c.Decimal(nullable: false, precision: 18, scale: 2),
                        NgayApDung = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.SanPham", t => t.MaThuoc, cascadeDelete: true)
                .Index(t => t.MaThuoc);
            
            CreateTable(
                "dbo.QuaThuong",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TenQua = c.String(),
                        DiemYeuCau = c.Int(nullable: false),
                        HinhAnh = c.String(),
                        SoLuong = c.Int(nullable: false),
                        MaPhieuGiamGia = c.Int(nullable: false),
                        Coupon_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.PhieuGiamGia", t => t.Coupon_Id)
                .Index(t => t.Coupon_Id);
            
            CreateTable(
                "dbo.AspNetRoles",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Name = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "RoleNameIndex");
            
            CreateTable(
                "dbo.TonKho",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MaThuoc = c.Int(nullable: false),
                        SoLo = c.String(),
                        HanSD = c.DateTime(nullable: false),
                        SoLuongTon = c.Int(nullable: false),
                        NgayNhap = c.DateTime(nullable: false),
                        GiaNhap = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.SanPham", t => t.MaThuoc, cascadeDelete: true)
                .Index(t => t.MaThuoc);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.TonKho", "MaThuoc", "dbo.SanPham");
            DropForeignKey("dbo.AspNetUserRoles", "RoleId", "dbo.AspNetRoles");
            DropForeignKey("dbo.QuaThuong", "Coupon_Id", "dbo.PhieuGiamGia");
            DropForeignKey("dbo.GiaBan", "MaThuoc", "dbo.SanPham");
            DropForeignKey("dbo.ChiTietToaThuoc", "MaSP", "dbo.SanPham");
            DropForeignKey("dbo.ChiTietToaThuoc", "MaToa", "dbo.ToaThuoc");
            DropForeignKey("dbo.ChiTietKhuyenMai", "maSP", "dbo.SanPham");
            DropForeignKey("dbo.ChiTietKhuyenMai", "MaKM", "dbo.KhuyenMai");
            DropForeignKey("dbo.ChiTietHoaDon", "MaSP", "dbo.SanPham");
            DropForeignKey("dbo.ChiTietHoaDon", "MaHD", "dbo.HoaDon");
            DropForeignKey("dbo.HoaDon", "MaNV", "dbo.NhanVien");
            DropForeignKey("dbo.PhieuNhap", "MaPhieuDeXuat", "dbo.PhieuDeXuat");
            DropForeignKey("dbo.PhieuDeXuat", "maNCC", "dbo.NhaCungCap");
            DropForeignKey("dbo.ChiTietPhieuDeXuat", "MaSP", "dbo.SanPham");
            DropForeignKey("dbo.ChiTietPhieuDeXuat", "MaPhieuDeXuat", "dbo.PhieuDeXuat");
            DropForeignKey("dbo.PhieuNhap", "MaNV_Lap", "dbo.NhanVien");
            DropForeignKey("dbo.ChiTietPhieuNhap", "maSP", "dbo.SanPham");
            DropForeignKey("dbo.SanPham", "maLoai", "dbo.DanhMuc");
            DropForeignKey("dbo.DanhMuc", "MaLoaiDanhMuc", "dbo.LoaiDanhMuc");
            DropForeignKey("dbo.SanPham", "maNCC", "dbo.NhaCungCap");
            DropForeignKey("dbo.ChiTietPhieuNhap", "MaPhieuNhap", "dbo.PhieuNhap");
            DropForeignKey("dbo.NhanVien", "MaChucVu", "dbo.ChucVu");
            DropForeignKey("dbo.NhanVien", "AccountId", "dbo.AspNetUsers");
            DropForeignKey("dbo.HoaDon", "MaKH", "dbo.KhachHang");
            DropForeignKey("dbo.ToaThuoc", "MaHD", "dbo.HoaDon");
            DropForeignKey("dbo.ToaThuoc", "MaKH", "dbo.KhachHang");
            DropForeignKey("dbo.QuanLyPhieuGiamGia", "MaHD", "dbo.HoaDon");
            DropForeignKey("dbo.QuanLyPhieuGiamGia", "MaKhachHang", "dbo.KhachHang");
            DropForeignKey("dbo.QuanLyPhieuGiamGia", "MaPhieuGiamGia", "dbo.PhieuGiamGia");
            DropForeignKey("dbo.KhachHang", "AccountId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserRoles", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserLogins", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserClaims", "UserId", "dbo.AspNetUsers");
            DropIndex("dbo.TonKho", new[] { "MaThuoc" });
            DropIndex("dbo.AspNetRoles", "RoleNameIndex");
            DropIndex("dbo.QuaThuong", new[] { "Coupon_Id" });
            DropIndex("dbo.GiaBan", new[] { "MaThuoc" });
            DropIndex("dbo.ChiTietToaThuoc", new[] { "MaSP" });
            DropIndex("dbo.ChiTietToaThuoc", new[] { "MaToa" });
            DropIndex("dbo.ChiTietKhuyenMai", new[] { "maSP" });
            DropIndex("dbo.ChiTietKhuyenMai", new[] { "MaKM" });
            DropIndex("dbo.ChiTietPhieuDeXuat", new[] { "MaSP" });
            DropIndex("dbo.ChiTietPhieuDeXuat", new[] { "MaPhieuDeXuat" });
            DropIndex("dbo.PhieuDeXuat", new[] { "maNCC" });
            DropIndex("dbo.DanhMuc", new[] { "MaLoaiDanhMuc" });
            DropIndex("dbo.SanPham", new[] { "maNCC" });
            DropIndex("dbo.SanPham", new[] { "maLoai" });
            DropIndex("dbo.ChiTietPhieuNhap", new[] { "maSP" });
            DropIndex("dbo.ChiTietPhieuNhap", new[] { "MaPhieuNhap" });
            DropIndex("dbo.PhieuNhap", new[] { "MaPhieuDeXuat" });
            DropIndex("dbo.PhieuNhap", new[] { "MaNV_Lap" });
            DropIndex("dbo.NhanVien", new[] { "AccountId" });
            DropIndex("dbo.NhanVien", new[] { "MaChucVu" });
            DropIndex("dbo.ToaThuoc", new[] { "MaHD" });
            DropIndex("dbo.ToaThuoc", new[] { "MaKH" });
            DropIndex("dbo.QuanLyPhieuGiamGia", new[] { "MaHD" });
            DropIndex("dbo.QuanLyPhieuGiamGia", new[] { "MaKhachHang" });
            DropIndex("dbo.QuanLyPhieuGiamGia", new[] { "MaPhieuGiamGia" });
            DropIndex("dbo.AspNetUserRoles", new[] { "RoleId" });
            DropIndex("dbo.AspNetUserRoles", new[] { "UserId" });
            DropIndex("dbo.AspNetUserLogins", new[] { "UserId" });
            DropIndex("dbo.AspNetUserClaims", new[] { "UserId" });
            DropIndex("dbo.AspNetUsers", "UserNameIndex");
            DropIndex("dbo.KhachHang", new[] { "AccountId" });
            DropIndex("dbo.HoaDon", new[] { "MaNV" });
            DropIndex("dbo.HoaDon", new[] { "MaKH" });
            DropIndex("dbo.ChiTietHoaDon", new[] { "MaSP" });
            DropIndex("dbo.ChiTietHoaDon", new[] { "MaHD" });
            DropTable("dbo.TonKho");
            DropTable("dbo.AspNetRoles");
            DropTable("dbo.QuaThuong");
            DropTable("dbo.GiaBan");
            DropTable("dbo.ChiTietToaThuoc");
            DropTable("dbo.KhuyenMai");
            DropTable("dbo.ChiTietKhuyenMai");
            DropTable("dbo.ChiTietPhieuDeXuat");
            DropTable("dbo.PhieuDeXuat");
            DropTable("dbo.LoaiDanhMuc");
            DropTable("dbo.DanhMuc");
            DropTable("dbo.NhaCungCap");
            DropTable("dbo.SanPham");
            DropTable("dbo.ChiTietPhieuNhap");
            DropTable("dbo.PhieuNhap");
            DropTable("dbo.ChucVu");
            DropTable("dbo.NhanVien");
            DropTable("dbo.ToaThuoc");
            DropTable("dbo.PhieuGiamGia");
            DropTable("dbo.QuanLyPhieuGiamGia");
            DropTable("dbo.AspNetUserRoles");
            DropTable("dbo.AspNetUserLogins");
            DropTable("dbo.AspNetUserClaims");
            DropTable("dbo.AspNetUsers");
            DropTable("dbo.KhachHang");
            DropTable("dbo.HoaDon");
            DropTable("dbo.ChiTietHoaDon");
        }
    }
}

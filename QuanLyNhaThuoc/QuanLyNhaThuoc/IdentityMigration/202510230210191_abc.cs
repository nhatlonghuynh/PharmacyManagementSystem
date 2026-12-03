namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class abc : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ChiTietPhieuDeXuatNhaps",
                c => new
                    {
                        MaChiTiet = c.Int(nullable: false, identity: true),
                        MaPhieu = c.Int(nullable: false),
                        MaSanPham = c.Int(nullable: false),
                        SoLuongDeXuat = c.Int(nullable: false),
                        DonGiaDuKien = c.Decimal(nullable: false, storeType: "money"),
                        GhiChu = c.String(maxLength: 500),
                    })
                .PrimaryKey(t => t.MaChiTiet)
                .ForeignKey("dbo.PhieuDeXuatNhaps", t => t.MaPhieu, cascadeDelete: true)
                .ForeignKey("dbo.Products", t => t.MaSanPham, cascadeDelete: true)
                .Index(t => t.MaPhieu)
                .Index(t => t.MaSanPham);
            
            CreateTable(
                "dbo.PhieuDeXuatNhaps",
                c => new
                    {
                        MaPhieu = c.Int(nullable: false, identity: true),
                        SoPhieu = c.String(nullable: false, maxLength: 50),
                        NgayTao = c.DateTime(nullable: false),
                        NguoiTaoId = c.String(maxLength: 128),
                        MaNCC = c.Int(nullable: false),
                        TrangThai = c.Int(nullable: false),
                        NgayDuyet = c.DateTime(),
                        NguoiDuyetId = c.String(maxLength: 128),
                    })
                .PrimaryKey(t => t.MaPhieu)
                .ForeignKey("dbo.AspNetUsers", t => t.NguoiDuyetId)
                .ForeignKey("dbo.AspNetUsers", t => t.NguoiTaoId)
                .ForeignKey("dbo.Suppliers", t => t.MaNCC, cascadeDelete: true)
                .Index(t => t.NguoiTaoId)
                .Index(t => t.MaNCC)
                .Index(t => t.NguoiDuyetId);
            
            CreateTable(
                "dbo.Suppliers",
                c => new
                    {
                        MaNCC = c.Int(nullable: false, identity: true),
                        TenNCC = c.String(nullable: false, maxLength: 100),
                        TenLienLac = c.String(maxLength: 100),
                        SoDT = c.String(nullable: false),
                        Email = c.String(),
                        DiaChi = c.String(nullable: false, maxLength: 200),
                    })
                .PrimaryKey(t => t.MaNCC);
            
            CreateTable(
                "dbo.Inventories",
                c => new
                    {
                        MaTonKho = c.Int(nullable: false, identity: true),
                        ProductId = c.Int(nullable: false),
                        SoLuong = c.Int(nullable: false),
                        NgayCapNhat = c.DateTime(nullable: false),
                        Product_maSP = c.Int(),
                    })
                .PrimaryKey(t => t.MaTonKho)
                .ForeignKey("dbo.Products", t => t.Product_maSP)
                .Index(t => t.Product_maSP);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Inventories", "Product_maSP", "dbo.Products");
            DropForeignKey("dbo.ChiTietPhieuDeXuatNhaps", "MaSanPham", "dbo.Products");
            DropForeignKey("dbo.PhieuDeXuatNhaps", "MaNCC", "dbo.Suppliers");
            DropForeignKey("dbo.PhieuDeXuatNhaps", "NguoiTaoId", "dbo.AspNetUsers");
            DropForeignKey("dbo.PhieuDeXuatNhaps", "NguoiDuyetId", "dbo.AspNetUsers");
            DropForeignKey("dbo.ChiTietPhieuDeXuatNhaps", "MaPhieu", "dbo.PhieuDeXuatNhaps");
            DropIndex("dbo.Inventories", new[] { "Product_maSP" });
            DropIndex("dbo.PhieuDeXuatNhaps", new[] { "NguoiDuyetId" });
            DropIndex("dbo.PhieuDeXuatNhaps", new[] { "MaNCC" });
            DropIndex("dbo.PhieuDeXuatNhaps", new[] { "NguoiTaoId" });
            DropIndex("dbo.ChiTietPhieuDeXuatNhaps", new[] { "MaSanPham" });
            DropIndex("dbo.ChiTietPhieuDeXuatNhaps", new[] { "MaPhieu" });
            DropTable("dbo.Inventories");
            DropTable("dbo.Suppliers");
            DropTable("dbo.PhieuDeXuatNhaps");
            DropTable("dbo.ChiTietPhieuDeXuatNhaps");
        }
    }
}

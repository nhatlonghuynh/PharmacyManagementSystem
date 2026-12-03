namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class update0711 : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ChiTietPhieuDeXuatNhaps", "MaPhieu", "dbo.PhieuDeXuatNhaps");
            DropForeignKey("dbo.PhieuDeXuatNhaps", "NguoiDuyetId", "dbo.AspNetUsers");
            DropForeignKey("dbo.PhieuDeXuatNhaps", "NguoiTaoId", "dbo.AspNetUsers");
            DropForeignKey("dbo.PhieuDeXuatNhaps", "MaNCC", "dbo.Suppliers");
            DropForeignKey("dbo.ChiTietPhieuDeXuatNhaps", "MaSanPham", "dbo.Products");
            DropForeignKey("dbo.Inventories", "Product_maSP", "dbo.Products");
            DropIndex("dbo.ChiTietPhieuDeXuatNhaps", new[] { "MaPhieu" });
            DropIndex("dbo.ChiTietPhieuDeXuatNhaps", new[] { "MaSanPham" });
            DropIndex("dbo.PhieuDeXuatNhaps", new[] { "NguoiTaoId" });
            DropIndex("dbo.PhieuDeXuatNhaps", new[] { "MaNCC" });
            DropIndex("dbo.PhieuDeXuatNhaps", new[] { "NguoiDuyetId" });
            DropIndex("dbo.Inventories", new[] { "Product_maSP" });
            AddColumn("dbo.Products", "LuotMua", c => c.Int(nullable: false));
            AddColumn("dbo.Orders", "TrangThaiThanhToan", c => c.String());
            DropTable("dbo.ChiTietPhieuDeXuatNhaps");
            DropTable("dbo.PhieuDeXuatNhaps");
            DropTable("dbo.Suppliers");
            DropTable("dbo.Inventories");
        }
        
        public override void Down()
        {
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
                .PrimaryKey(t => t.MaTonKho);
            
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
                .PrimaryKey(t => t.MaPhieu);
            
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
                .PrimaryKey(t => t.MaChiTiet);
            
            DropColumn("dbo.Orders", "TrangThaiThanhToan");
            DropColumn("dbo.Products", "LuotMua");
            CreateIndex("dbo.Inventories", "Product_maSP");
            CreateIndex("dbo.PhieuDeXuatNhaps", "NguoiDuyetId");
            CreateIndex("dbo.PhieuDeXuatNhaps", "MaNCC");
            CreateIndex("dbo.PhieuDeXuatNhaps", "NguoiTaoId");
            CreateIndex("dbo.ChiTietPhieuDeXuatNhaps", "MaSanPham");
            CreateIndex("dbo.ChiTietPhieuDeXuatNhaps", "MaPhieu");
            AddForeignKey("dbo.Inventories", "Product_maSP", "dbo.Products", "maSP");
            AddForeignKey("dbo.ChiTietPhieuDeXuatNhaps", "MaSanPham", "dbo.Products", "maSP", cascadeDelete: true);
            AddForeignKey("dbo.PhieuDeXuatNhaps", "MaNCC", "dbo.Suppliers", "MaNCC", cascadeDelete: true);
            AddForeignKey("dbo.PhieuDeXuatNhaps", "NguoiTaoId", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.PhieuDeXuatNhaps", "NguoiDuyetId", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.ChiTietPhieuDeXuatNhaps", "MaPhieu", "dbo.PhieuDeXuatNhaps", "MaPhieu", cascadeDelete: true);
        }
    }
}

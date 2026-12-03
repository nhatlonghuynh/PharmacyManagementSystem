namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateNhapKho : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.WarehouseReceiptDetails",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MaPhieuNhap = c.Int(nullable: false),
                        maSP = c.String(),
                        SoLuong = c.Int(nullable: false),
                        SanPham_maSP = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.WarehouseReceipts", t => t.MaPhieuNhap, cascadeDelete: true)
                .ForeignKey("dbo.SanPham", t => t.SanPham_maSP)
                .Index(t => t.MaPhieuNhap)
                .Index(t => t.SanPham_maSP);
            
            CreateTable(
                "dbo.WarehouseReceipts",
                c => new
                    {
                        MaPhieuNhap = c.Int(nullable: false, identity: true),
                        NgayLap = c.DateTime(nullable: false),
                        NgayDuyet = c.DateTime(),
                        NguoiLap = c.String(),
                        TrangThai = c.String(),
                        GhiChu = c.String(),
                    })
                .PrimaryKey(t => t.MaPhieuNhap);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.WarehouseReceiptDetails", "SanPham_maSP", "dbo.SanPham");
            DropForeignKey("dbo.WarehouseReceiptDetails", "MaPhieuNhap", "dbo.WarehouseReceipts");
            DropIndex("dbo.WarehouseReceiptDetails", new[] { "SanPham_maSP" });
            DropIndex("dbo.WarehouseReceiptDetails", new[] { "MaPhieuNhap" });
            DropTable("dbo.WarehouseReceipts");
            DropTable("dbo.WarehouseReceiptDetails");
        }
    }
}

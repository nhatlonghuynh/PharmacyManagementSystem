namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class update1811 : DbMigration
    {
        public override void Up()
        {
            
        }
        
        public override void Down()
        {
            AddColumn("dbo.SanPham", "LuotMua", c => c.Int(nullable: false));
            AddColumn("dbo.SanPham", "tonKho", c => c.Int(nullable: false));
            AddColumn("dbo.SanPham", "hanSD", c => c.DateTime(nullable: false));
            AddColumn("dbo.SanPham", "donGia", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            DropForeignKey("dbo.TonKho", "maSP", "dbo.SanPham");
            DropForeignKey("dbo.GiaBan", "maSP", "dbo.SanPham");
            DropIndex("dbo.TonKho", new[] { "maSP" });
            DropIndex("dbo.GiaBan", new[] { "maSP" });
            DropColumn("dbo.PhieuNhap", "NguoiDuyet");
            DropColumn("dbo.PhieuNhap", "NgayNhapHang");
            DropColumn("dbo.ChiTietPhieuNhap", "ThanhTien");
            DropColumn("dbo.ChiTietPhieuNhap", "GiaNhap");
            DropColumn("dbo.ChiTietPhieuNhap", "HanSD");
            DropColumn("dbo.ChiTietPhieuNhap", "SoLo");
            DropColumn("dbo.SanPham", "TrangThai");
            DropTable("dbo.TonKho");
            DropTable("dbo.GiaBan");
        }
    }
}

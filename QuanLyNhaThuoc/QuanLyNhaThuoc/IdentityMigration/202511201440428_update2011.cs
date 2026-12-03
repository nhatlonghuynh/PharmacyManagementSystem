namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class update2011 : DbMigration
    {
        public override void Up()
        {
           
        }
        
        public override void Down()
        {
            AddColumn("dbo.ChiTietHoaDon", "MaKM", c => c.Int(nullable: false));
            DropForeignKey("dbo.DanhMuc", "MaLoaiDanhMuc", "dbo.LoaiDanhMuc");
            DropForeignKey("dbo.ToaThuoc", "MaKH", "dbo.AspNetUsers");
            DropForeignKey("dbo.ToaThuoc", "MaHD", "dbo.HoaDon");
            DropIndex("dbo.DanhMuc", new[] { "MaLoaiDanhMuc" });
            DropIndex("dbo.ToaThuoc", new[] { "MaHD" });
            DropIndex("dbo.ToaThuoc", new[] { "MaKH" });
            DropColumn("dbo.DanhMuc", "MaLoaiDanhMuc");
            DropTable("dbo.LoaiDanhMuc");
            DropTable("dbo.ToaThuoc");
            CreateIndex("dbo.ChiTietHoaDon", "MaKM");
            AddForeignKey("dbo.ChiTietHoaDon", "MaKM", "dbo.KhuyenMai", "MaKM", cascadeDelete: true);
        }
    }
}

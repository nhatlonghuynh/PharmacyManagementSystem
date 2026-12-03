namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updatedatabase1811 : DbMigration
    {
        public override void Up()
        {
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ChiTietHoaDon", "MaKM", "dbo.KhuyenMai");
            DropForeignKey("dbo.QuanLyPhieuGiamGia", "MaKhachHang", "dbo.AspNetUsers");
            DropForeignKey("dbo.QuanLyPhieuGiamGia", "MaHD", "dbo.HoaDon");
            DropForeignKey("dbo.QuanLyPhieuGiamGia", "MaPhieuGiamGia", "dbo.PhieuGiamGia");
            DropForeignKey("dbo.DiemThuong", "User_Id", "dbo.AspNetUsers");
            DropForeignKey("dbo.LichSuDoiThuong", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.LichSuDoiThuong", "MaQua", "dbo.QuaThuong");
            DropForeignKey("dbo.QuaThuong", "Coupon_Id", "dbo.PhieuGiamGia");
            DropIndex("dbo.QuanLyPhieuGiamGia", new[] { "MaHD" });
            DropIndex("dbo.QuanLyPhieuGiamGia", new[] { "MaKhachHang" });
            DropIndex("dbo.QuanLyPhieuGiamGia", new[] { "MaPhieuGiamGia" });
            DropIndex("dbo.DiemThuong", new[] { "User_Id" });
            DropIndex("dbo.QuaThuong", new[] { "Coupon_Id" });
            DropIndex("dbo.LichSuDoiThuong", new[] { "MaQua" });
            DropIndex("dbo.LichSuDoiThuong", new[] { "UserId" });
            DropIndex("dbo.ChiTietHoaDon", new[] { "MaKM" });
            DropColumn("dbo.ChiTietHoaDon", "MaKM");
            DropTable("dbo.QuanLyPhieuGiamGia");
            DropTable("dbo.DiemThuong");
            DropTable("dbo.PhieuGiamGia");
            DropTable("dbo.QuaThuong");
            DropTable("dbo.LichSuDoiThuong");
        }
    }
}

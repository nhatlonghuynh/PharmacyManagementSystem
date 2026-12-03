namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RenameColumnsToVietnamese3 : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.TaiKhoan", name: "EmailConfirmed", newName: "XacNhanEmail");
            RenameColumn(table: "dbo.TaiKhoan", name: "PhoneNumberConfirmed", newName: "XacNhanSoDienThoai");
            RenameColumn(table: "dbo.TaiKhoan", name: "TwoFactorEnabled", newName: "XacThuc2Lop");
            RenameColumn(table: "dbo.TaiKhoan", name: "LockoutEndDateUtc", newName: "ThoiGianKetThucKhoaTaiKhoan");
            RenameColumn(table: "dbo.TaiKhoan", name: "LockoutEnabled", newName: "KhoaTuDong");
            RenameColumn(table: "dbo.TaiKhoan", name: "AccessFailedCount", newName: "SoLanDangNhapSai");
            AddColumn("dbo.TaiKhoan", "NgayTao", c => c.DateTime(nullable: false));
            DropColumn("dbo.TaiKhoan", "CreatedDate");
        }
        
        public override void Down()
        {
            AddColumn("dbo.TaiKhoan", "CreatedDate", c => c.DateTime(nullable: false));
            DropColumn("dbo.TaiKhoan", "NgayTao");
            RenameColumn(table: "dbo.TaiKhoan", name: "SoLanDangNhapSai", newName: "AccessFailedCount");
            RenameColumn(table: "dbo.TaiKhoan", name: "KhoaTuDong", newName: "LockoutEnabled");
            RenameColumn(table: "dbo.TaiKhoan", name: "ThoiGianKetThucKhoaTaiKhoan", newName: "LockoutEndDateUtc");
            RenameColumn(table: "dbo.TaiKhoan", name: "XacThuc2Lop", newName: "TwoFactorEnabled");
            RenameColumn(table: "dbo.TaiKhoan", name: "XacNhanSoDienThoai", newName: "PhoneNumberConfirmed");
            RenameColumn(table: "dbo.TaiKhoan", name: "XacNhanEmail", newName: "EmailConfirmed");
        }
    }
}

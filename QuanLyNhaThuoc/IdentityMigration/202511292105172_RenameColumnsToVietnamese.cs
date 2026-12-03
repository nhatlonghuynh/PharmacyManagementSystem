namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RenameColumnsToVietnamese : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.TaiKhoan", name: "Id", newName: "MaTaiKhoan");
            RenameColumn(table: "dbo.TaiKhoan", name: "PasswordHash", newName: "MatKhau");
            RenameColumn(table: "dbo.TaiKhoan", name: "SecurityStamp", newName: "ChuoiBaoMat");
            RenameColumn(table: "dbo.TaiKhoan", name: "PhoneNumber", newName: "SoDienThoai");
            RenameColumn(table: "dbo.TaiKhoan", name: "UserName", newName: "TenDangNhap");
            RenameColumn(table: "dbo.VaiTro", name: "Id", newName: "MaVaiTro");
            RenameColumn(table: "dbo.VaiTro", name: "Name", newName: "TenVaiTro");
        }
        
        public override void Down()
        {
            RenameColumn(table: "dbo.VaiTro", name: "TenVaiTro", newName: "Name");
            RenameColumn(table: "dbo.VaiTro", name: "MaVaiTro", newName: "Id");
            RenameColumn(table: "dbo.TaiKhoan", name: "TenDangNhap", newName: "UserName");
            RenameColumn(table: "dbo.TaiKhoan", name: "SoDienThoai", newName: "PhoneNumber");
            RenameColumn(table: "dbo.TaiKhoan", name: "ChuoiBaoMat", newName: "SecurityStamp");
            RenameColumn(table: "dbo.TaiKhoan", name: "MatKhau", newName: "PasswordHash");
            RenameColumn(table: "dbo.TaiKhoan", name: "MaTaiKhoan", newName: "Id");
        }
    }
}

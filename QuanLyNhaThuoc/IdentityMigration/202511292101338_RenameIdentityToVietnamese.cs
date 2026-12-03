namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RenameIdentityToVietnamese : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.AspNetUsers", newName: "TaiKhoan");
            RenameTable(name: "dbo.AspNetUserClaims", newName: "TaiKhoan_Claims");
            RenameTable(name: "dbo.AspNetUserLogins", newName: "TaiKhoan_Logins");
            RenameTable(name: "dbo.AspNetUserRoles", newName: "PhanQuyen");
            RenameTable(name: "dbo.AspNetRoles", newName: "VaiTro");
        }
        
        public override void Down()
        {
            RenameTable(name: "dbo.VaiTro", newName: "AspNetRoles");
            RenameTable(name: "dbo.PhanQuyen", newName: "AspNetUserRoles");
            RenameTable(name: "dbo.TaiKhoan_Logins", newName: "AspNetUserLogins");
            RenameTable(name: "dbo.TaiKhoan_Claims", newName: "AspNetUserClaims");
            RenameTable(name: "dbo.TaiKhoan", newName: "AspNetUsers");
        }
    }
}

namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RenameColumnsToVietnamese2 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.TaiKhoan", "TenNguoiDung", c => c.String());
            DropColumn("dbo.TaiKhoan", "FullName");
        }
        
        public override void Down()
        {
            AddColumn("dbo.TaiKhoan", "FullName", c => c.String());
            DropColumn("dbo.TaiKhoan", "TenNguoiDung");
        }
    }
}

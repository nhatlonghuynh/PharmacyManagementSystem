namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateYourModel : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Brands", "tenNCC", c => c.String(nullable: false));
            AlterColumn("dbo.Brands", "diaChi", c => c.String(nullable: false));
            AlterColumn("dbo.Brands", "SDT", c => c.String(nullable: false));
            AlterColumn("dbo.Categories", "tenLoai", c => c.String(nullable: false));
            AlterColumn("dbo.Products", "tenSP", c => c.String(nullable: false));
            AlterColumn("dbo.Products", "CachSD", c => c.String(nullable: false));
            AlterColumn("dbo.Products", "donVi", c => c.String(nullable: false));
            AlterColumn("dbo.Products", "hanSD", c => c.DateTime(nullable: false));
            AlterColumn("dbo.Products", "congDung", c => c.String(nullable: false));
            AlterColumn("dbo.Products", "thanhPhan", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Products", "thanhPhan", c => c.String());
            AlterColumn("dbo.Products", "congDung", c => c.String());
            AlterColumn("dbo.Products", "hanSD", c => c.DateTime());
            AlterColumn("dbo.Products", "donVi", c => c.String());
            AlterColumn("dbo.Products", "CachSD", c => c.String());
            AlterColumn("dbo.Products", "tenSP", c => c.String());
            AlterColumn("dbo.Categories", "tenLoai", c => c.String());
            AlterColumn("dbo.Brands", "SDT", c => c.String());
            AlterColumn("dbo.Brands", "diaChi", c => c.String());
            AlterColumn("dbo.Brands", "tenNCC", c => c.String());
        }
    }
}

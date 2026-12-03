namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updateChuyenKhoan : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Orders", "GhiChu", c => c.String());
            AddColumn("dbo.Orders", "AnhChuyenKhoang", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Orders", "AnhChuyenKhoang");
            DropColumn("dbo.Orders", "GhiChu");
        }
    }
}

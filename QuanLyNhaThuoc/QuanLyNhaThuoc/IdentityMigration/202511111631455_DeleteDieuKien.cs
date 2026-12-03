namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DeleteDieuKien : DbMigration
    {
        public override void Up()
        {

        }
        
        public override void Down()
        {
            AddColumn("dbo.KhuyenMai", "DieuKien", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
    }
}

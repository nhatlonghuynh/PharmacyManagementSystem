namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updateTrangthia : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Orders", "TrangThai", c => c.String(maxLength: 255));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Orders", "TrangThai", c => c.String(maxLength: 50));
        }
    }
}

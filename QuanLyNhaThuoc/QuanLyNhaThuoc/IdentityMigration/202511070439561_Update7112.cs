namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Update7112 : DbMigration
    {
        public override void Up()
        {

        }
        
        public override void Down()
        {
            DropColumn("dbo.Orders", "NgayNhanHang");
            DropColumn("dbo.Orders", "NgayDuyet");
        }
    }
}

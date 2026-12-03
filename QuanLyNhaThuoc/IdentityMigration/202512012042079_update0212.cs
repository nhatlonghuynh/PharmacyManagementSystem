namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class update0212 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.NhaCungCap", "SDT", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.NhaCungCap", "SDT", c => c.String());
        }
    }
}

namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class khoakm : DbMigration
    {
        public override void Up()
        {
            DropPrimaryKey("dbo.Promotions");
            AlterColumn("dbo.Promotions", "MaKM", c => c.Int(nullable: false, identity: true));
            AddPrimaryKey("dbo.Promotions", "MaKM");
        }
        
        public override void Down()
        {
            DropPrimaryKey("dbo.Promotions");
            AlterColumn("dbo.Promotions", "MaKM", c => c.String(nullable: false, maxLength: 128));
            AddPrimaryKey("dbo.Promotions", "MaKM");
        }
    }
}

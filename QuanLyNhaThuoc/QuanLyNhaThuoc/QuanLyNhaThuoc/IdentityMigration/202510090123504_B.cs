namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class B : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Categories", "tenLoai", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Categories", "tenLoai", c => c.Int(nullable: false));
        }
    }
}

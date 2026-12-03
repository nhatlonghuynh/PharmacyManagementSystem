namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class A : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Products", "anh", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Products", "anh");
        }
    }
}

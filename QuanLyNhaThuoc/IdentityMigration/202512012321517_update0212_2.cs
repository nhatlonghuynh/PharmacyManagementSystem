namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class update0212_2 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.QuaThuong", "MaPhieuGiamGia", c => c.Int());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.QuaThuong", "MaPhieuGiamGia", c => c.Int(nullable: false));
        }
    }
}

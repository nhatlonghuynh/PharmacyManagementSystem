namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class update0312 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.HoaDon", "DiaChiNhanHang", c => c.String(maxLength: 255));
            AddColumn("dbo.HoaDon", "PayOSOrderCode", c => c.String());
            AddColumn("dbo.HoaDon", "HinhThucNhanHang", c => c.String());
            AddColumn("dbo.HoaDon", "DiemDaDung", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.HoaDon", "DiemDaDung");
            DropColumn("dbo.HoaDon", "HinhThucNhanHang");
            DropColumn("dbo.HoaDon", "PayOSOrderCode");
            DropColumn("dbo.HoaDon", "DiaChiNhanHang");
        }
    }
}

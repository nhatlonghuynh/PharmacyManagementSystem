namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CreateTableKhuyenMai : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Promotions",
                c => new
                    {
                        MaKM = c.String(nullable: false, maxLength: 128),
                        TenKM = c.String(),
                        MoTa = c.String(),
                        hinhAnh = c.String(),
                        GiaTri = c.Decimal(nullable: false, precision: 18, scale: 2),
                        DieuKien = c.Decimal(nullable: false, precision: 18, scale: 2),
                        NgayBatDau = c.DateTime(nullable: false),
                        NgayKetThuc = c.DateTime(nullable: false),
                        TrangThai = c.Boolean(nullable: false),
                        NgayTao = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.MaKM);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Promotions");
        }
    }
}
